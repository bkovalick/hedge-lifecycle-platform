namespace HedgeLifecyclePlatform.Core.Models
{
    /// <summary>Row in ref.MarketIndex.</summary>
    public sealed class MarketIndex
    {
        public string IndexCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Currency { get; set; } = string.Empty;
        public string? Exchange { get; set; }
    }
}
