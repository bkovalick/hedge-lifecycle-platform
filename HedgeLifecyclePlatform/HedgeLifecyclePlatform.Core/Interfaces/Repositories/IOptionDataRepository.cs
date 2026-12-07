using HedgeLifecyclePlatform.Core.Models;

namespace HedgeLifecyclePlatform.Core.Interfaces.Repositories
{
    public interface IOptionDataRepository
    {
        List<OptionChain> GetOptionChains(IEnumerable<string> symbols, string exchange, DateTime asOfDate);
    }
}