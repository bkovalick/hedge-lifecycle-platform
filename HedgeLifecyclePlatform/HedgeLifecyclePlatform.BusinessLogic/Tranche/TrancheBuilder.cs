using log4net;
using HedgeLifecyclePlatform.Core;
using HedgeLifecyclePlatform.Core.Models;
using HedgeLifecyclePlatform.Core.Interfaces.Tranche;

namespace HedgeLifecyclePlatform.BusinessLogic.Tranche
{
    public class TrancheBuilder : ITrancheBuilder
    {
        private static ILog _log = LogCreator.GetLogger(typeof(TrancheBuilder));

        public TrancheBuilder() 
        { }

        public List<OptionTranche> BuildActiveTranches(HedgingEngineContext context)
        {
            var runDate = context.ConfigRequest.RunDate;
            var contracts = context.ExistingContracts.OfType<RILAContract>().ToList();
            var closingSpots = context.ConfigRequest.ClosingSpots;
            var gaYield = context.ConfigRequest.GeneralAccountYield;
            var targetSpreadRate = context.ConfigRequest.TargetSpreadRate;

            _log.Info($"Starting tranche build. RunDate={runDate:yyyy-MM-dd}, Contracts={contracts.Count}," +
                $"ClosingSpots={closingSpots.Count}, GaYield={gaYield}, TargetSpreadRate={targetSpreadRate}");
            var contractGroupings = contracts
                .Where(c => c.Active)
                .GroupBy(s => (
                    Index: s.IndexCode.Trim().ToUpperInvariant(),
                    EffectiveDate: s.EffectiveDate.Date,
                    MaturityDate: s.MaturityDate.Date,
                    CapRate: s.CapRate ?? 0m,
                    BufferRate: s.BufferRate ?? 0m
                ));

            var tranches = new List<OptionTranche>();
            foreach(var group in contractGroupings)
            {
                var key = group.Key;
                var totalNotional = group.Sum(s => s.NotionalAmount);
                if (totalNotional <= 0)
                {
                    _log.Warn($"Skipping tranche group due to non-positive notional. Index={key.Index}, Maturity={key.MaturityDate:yyyy-MM-dd}, TotalNotional={totalNotional}");
                    continue;
                }

                var trancheId = BuildTrancheId(key);
                var initialSpot = ResolveInitialSpot(trancheId, group);
                decimal? refSpot = closingSpots.TryGetValue(key.Index, out var close) ? close : null;
                var marketIndex = key.Index;
                var maturityDate = key.MaturityDate;
                var effectiveDate = key.EffectiveDate;
                var capRate = key.CapRate;
                var bufferRate = key.BufferRate;
                var years = Math.Max((maturityDate.Date - effectiveDate.Date).TotalDays / 365.25, 1.0 / 365.25);
                var discountFactor = (decimal)Math.Pow((double)(1m + gaYield), years);
                var bondCost = Math.Round(totalNotional / discountFactor, 2);
                var spread = Math.Round(totalNotional * targetSpreadRate, 2);
                var optionBudget = totalNotional - bondCost - spread;
                var tranche = new OptionTranche
                {
                    TrancheId = trancheId,
                    Index = marketIndex,
                    EffectiveDate = effectiveDate,
                    MaturityDate = maturityDate,
                    Notional = totalNotional,
                    InitialSpot = initialSpot,
                    RefSpot = refSpot,
                    CapRate = capRate,
                    BufferRate = bufferRate,
                    CapStrike = Math.Round(initialSpot * (1 + capRate), 4),
                    BufferStrike = Math.Round(initialSpot * (1 - bufferRate), 4),
                    BondCost = bondCost,
                    OptionBudget = optionBudget,
                    ContractCount = group.Count()
                };
                tranches.Add(tranche);
            }
            return tranches;
        }

        /// <summary>
        /// Every contract in a tranche was issued on the same index on the same date, so they must
        /// share one initial spot. A missing or conflicting value is a data error: the strikes
        /// cannot be set, so the run fails rather than hedging off a guess.
        /// </summary>
        private static decimal ResolveInitialSpot(string trancheId, IEnumerable<RILAContract> contracts)
        {
            var missing = contracts.Count(c => c.InitialSpot is null or <= 0m);
            if (missing > 0)
            {
                _log.Error($"Tranche {trancheId}: {missing} contract(s) have no valid InitialSpot.");
                throw new InvalidOperationException($"Tranche '{trancheId}' has {missing} contract(s) without a valid InitialSpot.");
            }

            var distinctSpots = contracts.Select(c => c.InitialSpot!.Value).Distinct().ToList();
            if (distinctSpots.Count > 1)
            {
                _log.Error($"Tranche {trancheId}: conflicting InitialSpot values [{string.Join(", ", distinctSpots)}].");
                throw new InvalidOperationException($"Tranche '{trancheId}' has conflicting InitialSpot values: {string.Join(", ", distinctSpots)}.");
            }

            return distinctSpots[0];
        }

        private static string BuildTrancheId(
            (string Index, DateTime EffectiveDate, DateTime MaturityDate, decimal? CapRate, decimal? BufferRate) key)
        {
            int capBps = (int)Math.Round((key.CapRate ?? 0m) * 10_000m);
            int bufBps = (int)Math.Round((key.BufferRate ?? 0m) * 10_000m);

            return $"{key.EffectiveDate:yyyy-MM-dd}-{key.Index}-{key.MaturityDate:yyyy-MM-dd}-C{capBps}-B{bufBps}";
        }
    }
}