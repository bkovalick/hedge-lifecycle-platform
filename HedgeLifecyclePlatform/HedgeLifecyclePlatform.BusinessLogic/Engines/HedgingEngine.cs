using log4net;
using HedgeLifecyclePlatform.Core;
using HedgeLifecyclePlatform.Core.Models;
using HedgeLifecyclePlatform.Core.Interfaces.Engines;
using HedgeLifecyclePlatform.Core.Interfaces.Tranche;

namespace HedgeLifecyclePlatform.BusinessLogic.Engines
{
    public abstract class HedgingEngine : IHedgingEngine
    {
        private static ILog _log = LogCreator.GetLogger(typeof(HedgingEngine));
        private readonly ITrancheBuilder _trancheBuilder;

        public HedgingEngine(ITrancheBuilder trancheBuilder)
        {
            _trancheBuilder = trancheBuilder;
        }

        public virtual HedgingEngineResult RunHedgingEngine(HedgingEngineContext context)
        {
            _log.Warn($"{GetType().Name} does not override RunHedgingEngine; no hedging was performed.");
            return new HedgingEngineResult
            {
                Status = HedgingRunStatus.Succeeded
            };
        }
    }
}
