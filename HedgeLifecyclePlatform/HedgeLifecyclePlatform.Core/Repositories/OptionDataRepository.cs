using log4net;
using HedgeLifecyclePlatform.Core.Models;
using HedgeLifecyclePlatform.Core.Interfaces.Repositories;

namespace HedgeLifecyclePlatform.Core.Repositories
{
    public class OptionDataRepository : IOptionDataRepository
    {
        private static ILog _log = LogCreator.GetLogger(typeof(OptionDataRepository));

        public List<OptionChain> GetOptionChains(IEnumerable<string> symbols, string exchange, DateTime asOfDate)
        {
            _log.Info($"Loading option chains. Symbols={symbols.Count()}, Exchange={exchange ?? "default"}, AsOfDate={asOfDate:yyyy-MM-dd}");

            // TODO: replace with data access.
            _log.Warn("OptionDataRepository is not connected to a data source. Returning no option chains.");
            return new List<OptionChain>();
        }
    }
}