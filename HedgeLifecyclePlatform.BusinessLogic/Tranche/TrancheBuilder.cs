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
            var contracts = context.ExistingContracts;
            var closingSpots = context.ConfigRequest.ClosingSpots;
            var gaYield = context.ConfigRequest.GeneralAccountYield;
            var targetSpreadRate = context.ConfigRequest.TargetSpreadRate;

            _log.Info($"Starting tranche build. RunDate={runDate:yyyy-MM-dd}, Contracts={contracts.Count}," +
                $"ClosingSpots={closingSpots.Count}, GaYield={gaYield}, TargetSpreadRate={targetSpreadRate}");
            var contractGroupings = contracts
                .Where(c => c.Active)
                .GroupBy(s => (
                    Index: s.Index.Trim().ToUpperInvariant(),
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
                    _log.Warn($"Skipping tranche group due to negative notional. Index={key.Index}, Maturity={key.MaturityDate:yyyy-MM-dd}, TotalNotional={totalNotional}");
                    continue;
                }

                if (!closingSpots.ContainsKey(key.Index))
                {
                    _log.Error($"Closing spot missing for index '{key.Index}'. Cannot build tranche for this group.");
                    throw new InvalidOperationException($"Missing closing spot missing for index '{key.Index}'.");
                }

                var refSpot = closingSpots[key.Index];
                var marketIndex = key.Index;
                var maturityDate = key.MaturityDate;
                var effectiveDate = key.EffectiveDate;
                var capRate = key.CapRate;
                var bufferRate = key.BufferRate;
                var trancheId = BuildTrancheId(key);
                var years = Math.Max((maturityDate.Date - effectiveDate.Date).TotalDays / 365.25, 1.0 / 365.25);
                var discountFactor = (decimal)Math.Pow((double)(1m + gaYield), years);
                var bondCost = Math.Round(totalNotional / discountFactor, 2);
                var spread = Math.Round(totalNotional * targetSpreadRate, 2);
                var optionBudget = totalNotional - bondCost - spread;
                var tranche = new OptionTranche
                {
                    TrancheId = trancheId,
                    Index = marketIndex,
                    MaturityDate = maturityDate,
                    Notional = totalNotional,
                    RefSpot = refSpot,
                    CapRate = capRate,
                    BufferRate = bufferRate,
                    CapStrike = Math.Round(refSpot * (1 + capRate), 4),
                    BufferStrike = Math.Round(refSpot * (1 + bufferRate), 4),
                    BondCost = bondCost,
                    OptionBudget = optionBudget

                };
                tranches.Add(tranche);
            }
            return tranches;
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