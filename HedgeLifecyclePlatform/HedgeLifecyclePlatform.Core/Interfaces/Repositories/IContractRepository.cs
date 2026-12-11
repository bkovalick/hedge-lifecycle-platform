using HedgeLifecyclePlatform.Core.Models;

namespace HedgeLifecyclePlatform.Core.Interfaces.Repositories
{
    public interface IContractRepository
    {
        List<Contract> GetContracts(DateTime asOfDate);
    }
}