using HedgeLifecyclePlatform.Core.Models;

namespace HedgeLifecyclePlatform.Core.Interfaces.Repositories
{
    public interface IHedgingRunRepository
    {
        int? GetPriorRunId(DateTime runDate, string strategyType);
        void SaveHedgingRun(List<HedgingRun> hedgingRuns);
    }
}