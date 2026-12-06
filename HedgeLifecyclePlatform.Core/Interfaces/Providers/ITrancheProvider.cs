using HedgeLifecyclePlatform.Core.Models;

namespace HedgeLifecyclePlatform.Core.Interfaces.Providers
{
    public interface ITrancheProvider
    {
        List<OptionTranche> GetExistingTranches(DateTime asOfDate);
    }
}
