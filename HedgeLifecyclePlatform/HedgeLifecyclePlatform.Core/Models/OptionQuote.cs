namespace HedgeLifecyclePlatform.Core.Models
{
    /// <summary>Row in mkt.OptionQuote.</summary>
    public sealed class OptionQuote
    {
        public DateTime AsOfDate { get; set; }
        public string IndexCode { get; set; } = string.Empty;
        public DateTime ExpirationDate { get; set; }
        public decimal Strike { get; set; }
        /// <summary>'C' or 'P'.</summary>
        public string OptionType { get; set; } = string.Empty;
        public string? ContractSymbol { get; set; }
        public decimal? Bid { get; set; }
        public decimal? Ask { get; set; }
        public decimal? Last { get; set; }
        public decimal? ImpliedVol { get; set; }
        public int? Volume { get; set; }
        public int? OpenInterest { get; set; }
    }
}
