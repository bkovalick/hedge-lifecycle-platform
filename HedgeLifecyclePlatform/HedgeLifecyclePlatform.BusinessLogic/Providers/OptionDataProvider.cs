using log4net;
using HedgeLifecyclePlatform.Core;
using HedgeLifecyclePlatform.Core.Models;
using HedgeLifecyclePlatform.Core.Interfaces.Providers;
using HedgeLifecyclePlatform.Core.Interfaces.Repositories;

namespace HedgeLifecyclePlatform.BusinessLogic.Providers
{
    public class OptionDataProvider : IOptionDataProvider
    {
        private static ILog _log = LogCreator.GetLogger(typeof(OptionDataProvider));
        private readonly IOptionDataRepository _optionDataRepository;

        public OptionDataProvider(IOptionDataRepository optionDataRepository)
        {
            _optionDataRepository = optionDataRepository;
        }

        public OptionChain GetOptionChain(string symbol, DateTime asOfDate)
        {
            return GetOptionChain(symbol, null, asOfDate);
        }

        public OptionChain GetOptionChain(string symbol, string exchange, DateTime asOfDate)
        {
            if (string.IsNullOrWhiteSpace(symbol))
            {
                throw new ArgumentException("Symbol is required.", nameof(symbol));
            }

            var chain = GetOptionChains(new[] { symbol }, exchange, asOfDate).FirstOrDefault();

            if (chain == null)
            {
                _log.Warn($"No option chain found. Symbol={symbol}, Exchange={exchange ?? "default"}, AsOfDate={asOfDate:yyyy-MM-dd}");
            }

            return chain;
        }

        public List<OptionChain> GetOptionChains(IEnumerable<string> symbols, DateTime asOfDate)
        {
            return GetOptionChains(symbols, null, asOfDate);
        }

        public List<OptionChain> GetOptionChains(IEnumerable<string> symbols, string exchange, DateTime asOfDate)
        {
            if (symbols == null)
            {
                throw new ArgumentNullException(nameof(symbols));
            }

            var normalizedSymbols = symbols
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s.Trim().ToUpperInvariant())
                .Distinct()
                .ToList();

            var normalizedExchange = string.IsNullOrWhiteSpace(exchange)
                ? null
                : exchange.Trim().ToUpperInvariant();

            if (normalizedSymbols.Count == 0)
            {
                _log.Warn("No valid symbols supplied. Returning no option chains.");
                return new List<OptionChain>();
            }

            var chains = _optionDataRepository.GetOptionChains(normalizedSymbols, normalizedExchange, asOfDate)
                ?? new List<OptionChain>();

            _log.Info($"Option chains loaded. Requested={normalizedSymbols.Count}, Returned={chains.Count}, " +
                $"Exchange={normalizedExchange ?? "default"}, AsOfDate={asOfDate:yyyy-MM-dd}");

            var missing = normalizedSymbols
                .Except(chains.Select(c => c.Symbol), StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (missing.Count > 0)
            {
                _log.Warn($"Option chain missing for symbols: {string.Join(", ", missing)}");
            }

            return chains;
        }
    }
}
