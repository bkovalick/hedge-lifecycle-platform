using HedgeLifecyclePlatform.Core.Models;

namespace HedgeLifecyclePlatform.Core.Database.HedgeLifecycle
{
    public interface IMarketIndexDataGateway
    {
        List<MarketIndex> GetMarketIndexes();
        MarketIndex? GetMarketIndex(string indexCode);
    }
}
