using log4net;
using HedgeLifecyclePlatform.Core;
using HedgeLifecyclePlatform.Core.Models;
using HedgeLifecyclePlatform.Core.Database;
using HedgeLifecyclePlatform.Core.Database.HedgeLifecycle;

namespace HedgeLifecyclePlatform.Data.HedgeLifecycle
{
    public class HedgingRunDataGateway : GatewayBase, IHedgingRunDataGateway
    {
        private static ILog _log = LogCreator.GetLogger(typeof(HedgingRunDataGateway));

        public HedgingRunDataGateway(IHedgeLifecycleConnectionString connectionString)
            : base(connectionString.HedgeLifecycleConnectionString)
        {

        }

        public int? GetPriorRunId(DateTime runDate, string strategyType)
        {
            string sql = @"SELECT TOP (1) RunId
                        FROM [hedge].[HedgingRun]
                        WHERE RunDate < @runDate
                        AND StrategyType = @strategyType
                        AND IsOfficial = 1
                        ORDER BY RunDate DESC";

            var priorRunId = GetSingleFromDatabase<int?>(sql, new { runDate, strategyType });
            if (priorRunId is null)
            {
                _log.Warn($"No prior official run found. RunDate={runDate:yyyy-MM-dd}, StrategyType={strategyType}");
            }
            else
            {
                _log.Info($"Prior official run found. RunDate={runDate:yyyy-MM-dd}, StrategyType={strategyType}, PriorRunId={priorRunId}");
            }
            return priorRunId;
        }

        public void SaveHedgingRun(List<HedgingRun> hedgingRuns)
        {
            _log.Info($"Saving {hedgingRuns.Count} records to HedgingRun");
            if (hedgingRuns.Count > 0)
            {
                SaveDataBulkCopy(hedgingRuns, "[hedge].[HedgingRun]");
            }
        }
    }
}