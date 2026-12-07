using log4net;
using HedgeLifecyclePlatform.Core;
using HedgeLifecyclePlatform.Core.Models;
using HedgeLifecyclePlatform.Core.Interfaces.Providers;
using HedgeLifecyclePlatform.Core.Interfaces.Repositories;

namespace HedgeLifecyclePlatform.BusinessLogic.Providers
{
    public class ContractProvider : IContractProvider
    {
        private static ILog _log = LogCreator.GetLogger(typeof(ContractProvider));
        private readonly IContractRepository _contractRepository;

        public ContractProvider(IContractRepository contractRepository)
        {
            _contractRepository = contractRepository;
        }

        public List<RILAContract> GetContracts(DateTime asOfDate)
        {
            var contracts = _contractRepository.GetContracts(asOfDate) ?? new List<RILAContract>();
            _log.Info($"Contracts loaded. AsOfDate={asOfDate:yyyy-MM-dd}, Count={contracts.Count}");
            return contracts;
        }
    }
}