using HedgeLifecyclePlatform.Core.Models;

namespace HedgeLifecyclePlatform.Core.Interfaces.Repositories
{
    public interface ITrancheRepository
    {
        List<OptionTranche> GetTranches(DateTime asOfDate);
        void SaveTranches(IEnumerable<OptionTranche> tranches);
    }
}