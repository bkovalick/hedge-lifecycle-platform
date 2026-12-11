using HedgeLifecyclePlatform.Core.Models;

namespace HedgeLifecyclePlatform.Core.Database.HedgeLifecycle
{
    public interface IHedgingRunDataGateway
    {
        int? GetPriorRunId(DateTime runDate, string strategyType);
        void SaveHedgingRun(List<HedgingRun> hedgingRuns);
    }
}
