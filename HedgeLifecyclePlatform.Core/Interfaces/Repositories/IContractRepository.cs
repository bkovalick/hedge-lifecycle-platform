using HedgeLifecyclePlatform.Core.Models;

namespace HedgeLifecyclePlatform.Core.Interfaces.Repositories
{
    public interface IContractRepository
    {
        List<RILAContract> GetContracts(DateTime asOfDate);
    }
}