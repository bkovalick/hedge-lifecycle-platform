using HedgeLifecyclePlatform.Core.Database.HedgeLifecycle;
using HedgeLifecyclePlatform.Core.Interfaces.Repositories;

namespace HedgeLifecyclePlatform.Core.Repositories
{
    public class HedgingRunRepository : IHedgingRunRepository
    {
        private readonly IHedgingRunDataGateway _hedgingRunDataGateway;

        public HedgingRunRepository(IHedgingRunDataGateway hedgingRunDataGateway) 
        {
            _hedgingRunDataGateway = hedgingRunDataGateway;
        }

        public int? GetPriorRunId(DateTime runDate, string strategyType)
        {
            return _hedgingRunDataGateway.GetPriorRunId(runDate, strategyType);
        }
    }
}