using HedgeLifecyclePlatform.Core.Models;

namespace HedgeLifecyclePlatform.Core.Database.HedgeLifecycle
{
    public interface IHedgingRunMessageDataGateway
    {
        List<HedgingRunMessage> GetHedgingRunMessages(int runId);
        void SaveHedgingRunMessages(List<HedgingRunMessage> messages);
    }
}
