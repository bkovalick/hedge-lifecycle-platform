using log4net;
using HedgeLifecyclePlatform.Core.Models;
using HedgeLifecyclePlatform.Core.Interfaces.Repositories;

namespace HedgeLifecyclePlatform.Core.Repositories
{
    public class TrancheRepository : ITrancheRepository
    {
        private static ILog _log = LogCreator.GetLogger(typeof(TrancheRepository));

        public List<OptionTranche> GetTranches(DateTime asOfDate)
        {
            _log.Info($"Loading tranches. AsOfDate={asOfDate:yyyy-MM-dd}");

            // TODO: replace with data access.
            _log.Warn("TrancheRepository is not connected to a data source. Returning no tranches.");
            return new List<OptionTranche>();
        }

        public void SaveTranches(IEnumerable<OptionTranche> tranches)
        {
            _log.Info($"Saving tranches. Count={tranches?.Count() ?? 0}");

            // TODO: replace with data access.
            _log.Warn("TrancheRepository is not connected to a data source. Tranches were not saved.");
        }
    }
}