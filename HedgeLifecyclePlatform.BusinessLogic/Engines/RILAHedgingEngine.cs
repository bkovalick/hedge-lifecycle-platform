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
                context.ExistingContracts = new List<RILAContract>();  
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
                    InputTrancheCount = context.ExistingContracts.Count,
                    ActiveContractCount = context.ExistingContracts.Count(c => c.Active)
                }
            };

            var existingTranches = context.ExistingTranches ?? new List<OptionTranche>();
            var reuiltTranches = RebuildTranchesForActiveContracts(context);
            reuiltTranches = RecheckHedgeForExistingContracts(context, reuiltTranches);
            result.RebuiltTranches = reuiltTranches;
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

        private readonly record struct TrancheKey(
            string Index,
            DateTime MaturityDate,
            decimal? CapRate,
            decimal? BufferRate,
            decimal? RefSpot);

        private static TrancheKey GetTrancheKey(OptionTranche tranche)
        {
            return new TrancheKey(
                tranche.Index,
                tranche.MaturityDate.Date,
                tranche.CapRate,
                tranche.BufferRate,
                tranche.RefSpot);
        }

        private List<OptionTranche> RecheckHedgeForExistingContracts(
            HedgingEngineContext context,
            List<OptionTranche> rebuiltTranches)
        {
            _log.Info("Step 2/2: Check notional change for rehedge.");

            // Sum notionals per key so duplicate keys can't throw and are aggregated.
            var previousByKey = context.ExistingTranches
                .GroupBy(GetTrancheKey)
                .ToDictionary(g => g.Key, g => g.Sum(t => t.Notional ?? 0m));

            var matchedKeys = new HashSet<TrancheKey>();
            var unmatchedCount = 0;

            foreach (var tranche in rebuiltTranches)
            {
                var key = GetTrancheKey(tranche);

                if (previousByKey.TryGetValue(key, out var priorNotional))
                {
                    matchedKeys.Add(key);
                }
                else
                {
                    priorNotional = 0m;
                    unmatchedCount++;
                }

                tranche.NettingNotional = (tranche.Notional ?? 0m) - priorNotional;
            }

            var droppedCount = previousByKey.Keys.Count(k => !matchedKeys.Contains(k));
            _log.Info($"Step 2/2: complete. Rebuilt={rebuiltTranches.Count}, NewTranches={unmatchedCount}, " +
                $"ExistingWithoutRebuild={droppedCount}");

            return rebuiltTranches;
        }
    }
}