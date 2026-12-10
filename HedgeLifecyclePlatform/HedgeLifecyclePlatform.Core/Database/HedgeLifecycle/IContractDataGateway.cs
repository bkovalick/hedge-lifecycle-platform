using HedgeLifecyclePlatform.Core.Models;

namespace HedgeLifecyclePlatform.Core.Database.HedgeLifecycle
{
    public interface IContractDataGateway
    {
        List<ContractDefinition> GetContractDefinitions(DateTime asOfDate);
        void SaveContractDefinitions(List<ContractDefinition> definitions);
    }
}
