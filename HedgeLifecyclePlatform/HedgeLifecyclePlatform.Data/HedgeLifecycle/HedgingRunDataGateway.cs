using log4net;
using HedgeLifecyclePlatform.Core;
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

            return GetSingleFromDatabase<int?>(sql, new { runDate, strategyType } );
        }

        public void SaveHedgingRun()
        {

        }
    }
}