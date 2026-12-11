using HedgeLifecyclePlatform.Core.Models;

namespace HedgeLifecyclePlatform.Core.Interfaces.Tranche
{
    public interface ITrancheBuilder
    {
        List<OptionTranche> BuildActiveTranches(HedgingEngineContext context);
    }
}