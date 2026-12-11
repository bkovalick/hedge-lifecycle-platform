using log4net;
using HedgeLifecyclePlatform.Core;
using HedgeLifecyclePlatform.Core.Models;
using HedgeLifecyclePlatform.Core.Database;
using HedgeLifecyclePlatform.Core.Database.HedgeLifecycle;

namespace HedgeLifecyclePlatform.Data.HedgeLifecycle
{
    public class MarketIndexDataGateway : GatewayBase, IMarketIndexDataGateway
    {
        private static ILog _log = LogCreator.GetLogger(typeof(MarketIndexDataGateway));

        public MarketIndexDataGateway(IHedgeLifecycleConnectionString connectionString)
            : base(connectionString.HedgeLifecycleConnectionString)
        {

        }

        private const string Sql = @"SELECT IndexCode, Name, Currency, Exchange FROM [ref].[MarketIndex]";

        public List<MarketIndex> GetMarketIndexes()
        {
            var indexes = GetFromDatabase<MarketIndex>(Sql, new { }).ToList();
            _log.Info($"Loaded {indexes.Count} records from MarketIndex");
            return indexes;
        }

        public MarketIndex? GetMarketIndex(string indexCode)
        {
            var index = GetSingleFromDatabase<MarketIndex?>($"{Sql} WHERE IndexCode = @indexCode",
                new { indexCode = indexCode.Trim().ToUpperInvariant() });
            if (index is null)
            {
                _log.Warn($"Market index not found. IndexCode={indexCode}");
            }
            return index;
        }
    }
}
