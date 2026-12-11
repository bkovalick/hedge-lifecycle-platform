using HedgeLifecyclePlatform.Core.Models;

namespace HedgeLifecyclePlatform.Core.Interfaces.Providers
{
    public interface IOptionDataProvider
    {
        /// <summary>Gets the option chain for one symbol on the default exchange. Returns null if not found.</summary>
        OptionChain GetOptionChain(string symbol, DateTime asOfDate);

        /// <summary>Gets the option chain for one symbol on a specific exchange. Returns null if not found.</summary>
        OptionChain GetOptionChain(string symbol, string exchange, DateTime asOfDate);

        /// <summary>Gets option chains for several symbols on the default exchange.</summary>
        List<OptionChain> GetOptionChains(IEnumerable<string> symbols, DateTime asOfDate);

        /// <summary>Gets option chains for several symbols on a specific exchange.</summary>
        List<OptionChain> GetOptionChains(IEnumerable<string> symbols, string exchange, DateTime asOfDate);
    }
}
