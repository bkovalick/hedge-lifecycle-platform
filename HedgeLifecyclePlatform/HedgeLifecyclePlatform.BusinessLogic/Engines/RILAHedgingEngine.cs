using log4net;
using HedgeLifecyclePlatform.Core;
using HedgeLifecyclePlatform.Core.Models;
using HedgeLifecyclePlatform.Core.Interfaces.Tranche;

namespace HedgeLifecyclePlatform.BusinessLogic.Engines
{
    public class RILAHedgingEngine : HedgingEngine
    {
        private static ILog _log = LogCreator.GetLogger(typeof(RILAHedgingEngine));
        private readonly ITrancheBuilder _trancheBuilder;

        public RILAHedgingEngine(ITrancheBuilder trancheBuilder)
            : base(trancheBuilder) 
        {
            _trancheBuilder = trancheBuilder;
        }

        public override HedgingEngineResult RunHedgingEngine(HedgingEngineContext context)
        {
            var startTimeUtc = DateTime.UtcNow;
            _log.Info("RILAHedgingEngine started");

            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            if (context.ConfigRequest == null) 
            {
                throw new ArgumentException("ConfigRequest is required.", nameof(context));
            }

            if(context.ExistingContracts == null)
            {
                _log.Warn("ExistingContracts was null. Initializing empty contract list.");
                context.ExistingContracts = new List<Contract>();  
            }

            if (context.ExistingTranches == null)
            {
                _log.Warn("ExistingTranches was null. Initializing empty tranche list.");
                context.ExistingTranches = new List<OptionTranche>();
            }

            _log.Info($"Hedging request received. RequestId={context.ConfigRequest.RequestId}, " +
                $"Strategy={context.ConfigRequest.StrategyType}, RunDate={context.ConfigRequest.RunDate:yyyy-MM-dd}, " +
                $"AsOfDate={context.ConfigRequest.AsOfDate:yyyy-MM-dd}, EffectiveDate={context.ConfigRequest.EffectiveDate:yyyy-MM-dd}");
            _log.Info($"Hedging input snapshot. Contracts={context.ExistingContracts.Count}, " +
                $"ActiveContracts={context.ExistingContracts.Count(c => c.Active)}, " +
                $"Tranches={context.ExistingTranches.Count}, ClosingSpots = {context.ConfigRequest.ClosingSpots.Count}, " +
                $"BatchSize={context.ConfigRequest.BatchSize}");

            var result = new HedgingEngineResult
            {
                RunId = string.IsNullOrWhiteSpace(context.ConfigRequest.RequestId)
                    ? Guid.NewGuid().ToString() 
                    : context.ConfigRequest.RequestId,
                StartedAtUtc = startTimeUtc,
                Strategy = context.ConfigRequest.StrategyType.ToString(),
                ConfigRequest = context.ConfigRequest,
                Metrics = new HedgingEngineMetrics
                {
                    InputContractCount = context.ExistingContracts.Count,
                    InputTrancheCount = context.ExistingTranches.Count,
                    ActiveContractCount = context.ExistingContracts.Count(c => c.Active)
                }
            };

            WarnOnUnsupportedContracts(context, result);

            var existingTranches = context.ExistingTranches ?? new List<OptionTranche>();
            var rebuiltTranches = RebuildTranchesForActiveContracts(context);
            RecheckHedgeForExistingContracts(context, rebuiltTranches, result);
            result.RebuiltTranches = rebuiltTranches;
            result.ExistingTranches = existingTranches;
            result.Contracts = context.ExistingContracts;
            result.Messages.Add("Rebuilt tranche build complete");
            result.Messages.Add("Existing hedge recheck complete");
            result.Status = result.Warnings.Count > 0
                ? HedgingRunStatus.SucceededWithWarnings
                : HedgingRunStatus.Succeeded;
            result.CompletedAtUtc = DateTime.UtcNow;
            result.RecalculateMetrics();

            _log.Info($"Hedging run summary. RunId={result.RunId}, " +
                $"Status={result.Status}, " +
                $"InputContracts={result.Metrics.InputContractCount}, " +
                $"ActiveContracts={result.Metrics.ActiveContractCount}, " +
                $"InputTranches={result.Metrics.InputTrancheCount}, " +
                $"RebuiltTrancheCount={result.Metrics.RebuiltTrancheCount}, " +
                $"DurationMs={(result.CompletedAtUtc - result.StartedAtUtc).TotalMilliseconds:0)}");
            _log.Info("RILAHedgingEngine finished");
            return result;
        }

        private List<OptionTranche> RebuildTranchesForActiveContracts(HedgingEngineContext context)
        {
            _log.Info("Step 1/2: Build new tranches for active contracts.");
            var rebuiltTranches = _trancheBuilder.BuildActiveTranches(context);
            _log.Info("Step 1/2: complete.");
            return rebuiltTranches;
        }

        /// <summary>
        /// Nets each rebuilt tranche against the prior run's tranche with the same TrancheId.
        /// Prior tranches with no rebuilt counterpart are added back with Notional = 0 and
        /// NettingNotional = -prior; the maturity date tells downstream whether that is an
        /// unwind (surrenders) or an expiry.
        /// </summary>
        private void RecheckHedgeForExistingContracts(
            HedgingEngineContext context,
            List<OptionTranche> rebuiltTranches,
            HedgingEngineResult result)
        {
            _log.Info("Step 2/2: Check notional change for rehedge.");

            var unidentified = context.ExistingTranches.Count(t => string.IsNullOrWhiteSpace(t.TrancheId));
            if (unidentified > 0)
            {
                var message = $"{unidentified} existing tranche(s) have no TrancheId and were excluded from netting.";
                _log.Warn(message);
                result.Warnings.Add(message);
            }

            var previousById = context.ExistingTranches
                .Where(t => !string.IsNullOrWhiteSpace(t.TrancheId))
                .GroupBy(t => t.TrancheId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var newCount = 0;
            foreach (var tranche in rebuiltTranches)
            {
                var priorNotional = 0m;
                if (previousById.Remove(tranche.TrancheId, out var priorRows))
                {
                    priorNotional = priorRows.Sum(t => t.Notional ?? 0m);
                    WarnOnStrikeMismatch(tranche, priorRows, result);
                }
                else
                {
                    newCount++;
                }

                tranche.PriorNotional = priorNotional;
                tranche.NettingNotional = (tranche.Notional ?? 0m) - priorNotional;
            }

            // Prior tranches with no active contracts this run: emit a zero-notional row so the
            // netting (0 - prior) reaches the trading system. Rows already flat yesterday are skipped
            // so a closed tranche is reported once, not every day after.
            var droppedCount = 0;
            foreach (var (trancheId, priorRows) in previousById)
            {
                var priorNotional = priorRows.Sum(t => t.Notional ?? 0m);
                if (priorNotional == 0m)
                {
                    continue;
                }

                var entry = priorRows[0].Clone();
                entry.Notional = 0m;
                entry.NettingNotional = -priorNotional;
                entry.IsActive = false;
                rebuiltTranches.Add(entry);
                droppedCount++;

                _log.Info($"Tranche {trancheId} has no active contracts. Maturity={entry.MaturityDate:yyyy-MM-dd}, " +
                    $"PriorNotional={priorNotional}, NettingNotional={entry.NettingNotional}");
            }

            _log.Info($"Step 2/2: complete. Rebuilt={rebuiltTranches.Count}, NewTranches={newCount}, " +
                $"Dropped={droppedCount}");
        }

        /// <summary>
        /// The context holds the base Contract type, and this engine only hedges RILAContract.
        /// Anything else is skipped by the tranche build, so flag it rather than drop it silently.
        /// </summary>
        private static void WarnOnUnsupportedContracts(HedgingEngineContext context, HedgingEngineResult result)
        {
            var unsupported = context.ExistingContracts
                .Where(c => c is not RILAContract)
                .GroupBy(c => c.GetType().Name)
                .Select(g => $"{g.Key}={g.Count()}")
                .ToList();

            if (unsupported.Count == 0)
            {
                return;
            }

            var message = $"RILAHedgingEngine skipped contract(s) of unsupported type: {string.Join(", ", unsupported)}.";
            _log.Warn(message);
            result.Warnings.Add(message);
        }

        /// <summary>
        /// Strikes are fixed at issue, so a matched tranche whose initial spot differs from the
        /// prior run's points at a data problem (or prior tranches built under older logic).
        /// </summary>
        private static void WarnOnStrikeMismatch(OptionTranche rebuilt, List<OptionTranche> priorRows, HedgingEngineResult result)
        {
            var mismatched = priorRows
                .Where(p => p.InitialSpot.HasValue && p.InitialSpot != rebuilt.InitialSpot)
                .Select(p => p.InitialSpot)
                .Distinct()
                .ToList();

            if (mismatched.Count == 0)
            {
                return;
            }

            var message = $"Tranche {rebuilt.TrancheId}: rebuilt InitialSpot {rebuilt.InitialSpot} differs from prior " +
                $"[{string.Join(", ", mismatched)}]. Strikes may not match the booked trade.";
            _log.Warn(message);
            result.Warnings.Add(message);
        }
    }
}