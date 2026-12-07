namespace HedgeLifecyclePlatform.Core.Models
{
    public class OptionMarketData
    {
        public string Symbol { get; set; } = string.Empty;
        public string Exchange { get; set; } = string.Empty;
        public DateTime AsOfDate { get; set; }
        public decimal? ClosingSpot { get; set; }
        public string Currency { get; set; } = string.Empty;
    }
}