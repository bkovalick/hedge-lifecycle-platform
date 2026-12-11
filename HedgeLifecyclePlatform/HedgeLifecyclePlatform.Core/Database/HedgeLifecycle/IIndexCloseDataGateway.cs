using HedgeLifecyclePlatform.Core.Models;

namespace HedgeLifecyclePlatform.Core.Database.HedgeLifecycle
{
    public interface IIndexCloseDataGateway
    {
        List<IndexClose> GetIndexCloses(DateTime asOfDate);
        void SaveIndexCloses(List<IndexClose> closes);
    }
}
