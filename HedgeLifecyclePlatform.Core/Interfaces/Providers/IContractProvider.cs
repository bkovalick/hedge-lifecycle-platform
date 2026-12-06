using HedgeLifecyclePlatform.Core.Models;

namespace HedgeLifecyclePlatform.Core.Interfaces.Providers
{
    public interface IContractProvider
    {
        List<RILAContract> GetContracts(DateTime asOfDate);
    }
}
