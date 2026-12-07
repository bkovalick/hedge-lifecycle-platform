namespace HedgeLifecyclePlatform.Core.Models
{
    public class OptionChain
    {
        public string Symbol { get; set; } = string.Empty;
        public string Exchange { get; set; } = string.Empty;
        public string Currency { get; set; } = string.Empty;
        public decimal? UnderlyingPrice { get; set; }
        public DateTime AsOfDate { get; set; }
        public List<OptionContract> OptionContracts { get; set; } = new List<OptionContract>();
    }

    public enum OptionType
    {
        Call,
        Put
    }

    public class OptionContract
    {
        public string ContractSymbol { get; set; }
        public DateTime ExpirationDate { get; set; }
        public decimal StrikePrice { get; set; }
        public OptionType OptionType { get; set; }
        public decimal LastPrice { get; set; }
        public decimal BidPrice { get; set; }
        public decimal AskPrice { get; set; }
        public int Volume {  get; set; }
        public int OpenInterest {  get; set; }

        public OptionContract()
        {
        }
    }
}
