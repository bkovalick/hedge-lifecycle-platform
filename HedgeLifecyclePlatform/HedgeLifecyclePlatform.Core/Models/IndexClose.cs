namespace HedgeLifecyclePlatform.Core.Models
{
    /// <summary>Row in mkt.IndexClose.</summary>
    public sealed class IndexClose
    {
        public string IndexCode { get; set; } = string.Empty;
        public DateTime AsOfDate { get; set; }
        public decimal ClosingSpot { get; set; }
        public string Source { get; set; } = string.Empty;
    }
}
