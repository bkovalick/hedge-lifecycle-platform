using log4net;
using HedgeLifecyclePlatform.Core.Models;
using HedgeLifecyclePlatform.Core.Database.HedgeLifecycle;
using HedgeLifecyclePlatform.Core.Interfaces.Repositories;

namespace HedgeLifecyclePlatform.Core.Repositories
{
    public class HedgingRunRepository : IHedgingRunRepository
    {
        private static ILog _log = LogCreator.GetLogger(typeof(HedgingRunRepository));
        private readonly IHedgingRunDataGateway _hedgingRunDataGateway;
        private readonly IHedgingRunMessageDataGateway _hedgingRunMessageDataGateway;

        public HedgingRunRepository(
            IHedgingRunDataGateway hedgingRunDataGateway, 
            IHedgingRunMessageDataGateway hedgingRunMessageDataGateway)
        {
            _hedgingRunDataGateway = hedgingRunDataGateway;
            _hedgingRunMessageDataGateway = hedgingRunMessageDataGateway;
        }

        public int? GetPriorRunId(DateTime runDate, string strategyType)
        {
            _log.Info($"Get Prior RunId for date {runDate} and StrategyType {strategyType}.");
            return _hedgingRunDataGateway.GetPriorRunId(runDate, strategyType);
        }

        public void SaveHedgingRun(List<HedgingRun> hedgingRuns)
        {
            var firstEntry = hedgingRuns.FirstOrDefault();
            _log.Info($"Saving hedging run for RunDate {firstEntry?.RunDate}, " +
                $"StrategyType {firstEntry?.StrategyType} and " +
                $"RunId {firstEntry?.RunId}.");
            _hedgingRunDataGateway.SaveHedgingRun(hedgingRuns);
        }

        public List<HedgingRunMessage> GetHedgingRunMessages(int runId)
        {
            _log.Info($"Get Hedging Run Messages {runId}.");
            return _hedgingRunMessageDataGateway.GetHedgingRunMessages(runId);
        }

        public void SaveHedgingRunMessages(List<HedgingRunMessage> messages)
        {
            _log.Info($"Saving hedging run messages for RunId {messages.FirstOrDefault()?.RunId}.");
            _hedgingRunMessageDataGateway.SaveHedgingRunMessages(messages);
        }
    }
}