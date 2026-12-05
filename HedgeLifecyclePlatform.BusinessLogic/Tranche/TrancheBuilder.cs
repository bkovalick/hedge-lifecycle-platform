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
            
            
            return tranches;
        }
    }
}
