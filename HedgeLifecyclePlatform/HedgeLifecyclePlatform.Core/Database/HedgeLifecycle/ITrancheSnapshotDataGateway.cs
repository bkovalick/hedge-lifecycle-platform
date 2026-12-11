using HedgeLifecyclePlatform.Core.Models;

namespace HedgeLifecyclePlatform.Core.Database.HedgeLifecycle
{
    public interface ITrancheSnapshotDataGateway
    {
        List<TrancheSnapshot> GetTrancheSnapshot(int priorRunId);
        void SaveTrancheSnapshot(List<TrancheSnapshot> snapshot);
    }
}
