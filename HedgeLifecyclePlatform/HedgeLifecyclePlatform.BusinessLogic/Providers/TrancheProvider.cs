using log4net;
using HedgeLifecyclePlatform.Core;
using HedgeLifecyclePlatform.Core.Models;
using HedgeLifecyclePlatform.Core.Interfaces.Providers;
using HedgeLifecyclePlatform.Core.Interfaces.Repositories;

namespace HedgeLifecyclePlatform.BusinessLogic.Providers
{
    public class TrancheProvider : ITrancheProvider
    {
        private static ILog _log = LogCreator.GetLogger(typeof(TrancheProvider));
        private readonly ITrancheRepository _trancheRepository;

        public TrancheProvider(ITrancheRepository trancheRepository)
        {
            _trancheRepository = trancheRepository;
        }

        public List<OptionTranche> GetExistingTranches(int runId)
        {
            var tranches = _trancheRepository.GetTranches(runId) ?? new List<OptionTranche>();
            _log.Info($"Existing tranches loaded. RunId={runId}, Count={tranches.Count}");
            return tranches;
        }
    }
}