using log4net;
using HedgeLifecyclePlatform.Core;
using HedgeLifecyclePlatform.Core.Models;
using HedgeLifecyclePlatform.Core.Database;
using HedgeLifecyclePlatform.Core.Database.HedgeLifecycle;

namespace HedgeLifecyclePlatform.Data.HedgeLifecycle
{
    public class IndexCloseDataGateway : GatewayBase, IIndexCloseDataGateway
    {
        private static ILog _log = LogCreator.GetLogger(typeof(IndexCloseDataGateway));

        public IndexCloseDataGateway(IHedgeLifecycleConnectionString connectionString)
            : base(connectionString.HedgeLifecycleConnectionString)
        {

        }

        public List<IndexClose> GetIndexCloses(DateTime asOfDate)
        {
            const string sql = @"SELECT IndexCode, AsOfDate, ClosingSpot, Source
                        FROM [mkt].[IndexClose]
                        WHERE AsOfDate = @asOfDate";

            _log.Info($"Loading index closes. AsOfDate={asOfDate:yyyy-MM-dd}");
            var closes = GetFromDatabase<IndexClose>(sql, new { asOfDate = asOfDate.Date }).ToList();
            _log.Info($"Loaded {closes.Count} records from IndexClose");
            return closes;
        }

        public void SaveIndexCloses(List<IndexClose> closes)
        {
            _log.Info($"Saving {closes.Count} records to IndexClose");
            if (closes.Count > 0)
            {
                SaveDataBulkCopy(closes, "[mkt].[IndexClose]");
            }
        }
    }
}
