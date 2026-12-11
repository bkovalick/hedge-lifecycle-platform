using HedgeLifecyclePlatform.Core.Models;

namespace HedgeLifecyclePlatform.Core.Database.HedgeLifecycle
{
    public interface IOptionQuoteDataGateway
    {
        List<OptionQuote> GetOptionQuotes(DateTime asOfDate, string indexCode);
        void SaveOptionQuotes(List<OptionQuote> quotes);
    }
}
