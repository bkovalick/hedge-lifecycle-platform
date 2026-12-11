using log4net;
using HedgeLifecyclePlatform.Core;
using HedgeLifecyclePlatform.Core.Models;
using HedgeLifecyclePlatform.Core.Database;
using HedgeLifecyclePlatform.Core.Database.HedgeLifecycle;

namespace HedgeLifecyclePlatform.Data.HedgeLifecycle
{
    public class OptionQuoteDataGateway : GatewayBase, IOptionQuoteDataGateway
    {
        private static ILog _log = LogCreator.GetLogger(typeof(OptionQuoteDataGateway));

        public OptionQuoteDataGateway(IHedgeLifecycleConnectionString connectionString)
            : base(connectionString.HedgeLifecycleConnectionString)
        {

        }

        public List<OptionQuote> GetOptionQuotes(DateTime asOfDate, string indexCode)
        {
            const string sql = @"SELECT AsOfDate, IndexCode, ExpirationDate, Strike, OptionType, ContractSymbol,
                        Bid, Ask, Last, ImpliedVol, Volume, OpenInterest
                        FROM [mkt].[OptionQuote]
                        WHERE AsOfDate = @asOfDate AND IndexCode = @indexCode
                        ORDER BY ExpirationDate, Strike, OptionType";

            _log.Info($"Loading option quotes. AsOfDate={asOfDate:yyyy-MM-dd}, IndexCode={indexCode}");
            var quotes = GetFromDatabase<OptionQuote>(sql,
                new { asOfDate = asOfDate.Date, indexCode = indexCode.Trim().ToUpperInvariant() }).ToList();
            _log.Info($"Loaded {quotes.Count} records from OptionQuote");
            return quotes;
        }

        public void SaveOptionQuotes(List<OptionQuote> quotes)
        {
            _log.Info($"Saving {quotes.Count} records to OptionQuote");
            if (quotes.Count > 0)
            {
                SaveDataBulkCopy(quotes, "[mkt].[OptionQuote]");
            }
        }
    }
}
