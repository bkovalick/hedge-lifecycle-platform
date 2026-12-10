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
            return GetFromDatabase<MarketIndex>(Sql, new { }).ToList();
        }

        public MarketIndex? GetMarketIndex(string indexCode)
        {
            return GetSingleFromDatabase<MarketIndex?>($"{Sql} WHERE IndexCode = @indexCode",
                new { indexCode = indexCode.Trim().ToUpperInvariant() });
        }
    }
}
