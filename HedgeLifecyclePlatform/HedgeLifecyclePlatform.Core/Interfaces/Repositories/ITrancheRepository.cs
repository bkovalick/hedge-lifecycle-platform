using HedgeLifecyclePlatform.Core.Models;

namespace HedgeLifecyclePlatform.Core.Interfaces.Repositories
{
    public interface ITrancheRepository
    {
        List<OptionTranche> GetTranches(int runId);
        void SaveTranches(int runId, List<OptionTranche> tranches);
    }
}