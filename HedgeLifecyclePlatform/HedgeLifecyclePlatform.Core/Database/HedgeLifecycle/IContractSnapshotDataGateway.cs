using HedgeLifecyclePlatform.Core.Models;

namespace HedgeLifecyclePlatform.Core.Database.HedgeLifecycle
{
    public interface IContractSnapshotDataGateway
    {
        List<ContractSnapshot> GetContractSnapshot(DateTime asOfDate);
        void SaveContractSnapshot(List<ContractSnapshot> snapshot);
    }
}
