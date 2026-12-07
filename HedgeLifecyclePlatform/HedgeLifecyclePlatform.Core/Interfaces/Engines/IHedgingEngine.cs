using HedgeLifecyclePlatform.Core.Models;

namespace HedgeLifecyclePlatform.Core.Interfaces.Engines
{
    public interface IHedgingEngine
    {
        HedgingEngineResult RunHedgingEngine(HedgingEngineContext context);
    }
}
