using log4net;
using HedgeLifecyclePlatform.Core;
using HedgeLifecyclePlatform.Core.Models;
using HedgeLifecyclePlatform.Core.Interfaces.Engines;
using HedgeLifecyclePlatform.Core.Interfaces.Tranche;

namespace HedgeLifecyclePlatform.BusinessLogic.Engines
{
    public abstract class HedgingEngine : IHedgingEngine
    {
        private static ILog _log = LogCreator.GetLogger(typeof(RILAHedgingEngine));
        private readonly ITrancheBuilder _trancheBuilder;

        public HedgingEngine(ITrancheBuilder trancheBuilder)
        {
            _trancheBuilder = trancheBuilder;
        }

        public virtual HedgingEngineResult RunHedgingEngine(HedgingEngineContext context)
        {
            return new HedgingEngineResult { };
            //return new HedgingEngineResult
            //{
            //    Status = HedgingRunStatus.Succeeded
            //};
        }
    }
}
