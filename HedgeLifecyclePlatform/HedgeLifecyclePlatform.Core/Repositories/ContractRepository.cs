using log4net;
using HedgeLifecyclePlatform.Core.Models;
using HedgeLifecyclePlatform.Core.Interfaces.Repositories;

namespace HedgeLifecyclePlatform.Core.Repositories
{
    public class ContractRepository : IContractRepository
    {
        private static ILog _log = LogCreator.GetLogger(typeof(ContractRepository));

        public List<RILAContract> GetContracts(DateTime asOfDate)
        {
            _log.Info($"Loading contracts. AsOfDate={asOfDate:yyyy-MM-dd}");

            // TODO: replace with data access.
            _log.Warn("ContractRepository is not connected to a data source. Returning no contracts.");
            return new List<RILAContract>();
        }
    }
}