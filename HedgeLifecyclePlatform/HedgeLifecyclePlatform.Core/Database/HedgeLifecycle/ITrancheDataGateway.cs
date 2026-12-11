using HedgeLifecyclePlatform.Core.Models;

namespace HedgeLifecyclePlatform.Core.Database.HedgeLifecycle
{
    public interface ITrancheDataGateway
    {
        List<TrancheDefinition> GetTrancheDefinitionsForRun(int runId);
        List<string> GetExistingTrancheIds(IEnumerable<string> trancheIds);
        void SaveTrancheDefinitions(List<TrancheDefinition> definitions);
    }
}