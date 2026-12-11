namespace HedgeLifecyclePlatform.Core.Models
{
    /// <summary>
    /// Row in hedge.Tranche: terms fixed when the tranche is first built. Named to avoid
    /// clashing with the Tranche namespaces in Core and BusinessLogic.
    /// </summary>
    public sealed class TrancheDefinition
    {
        public string TrancheId { get; set; } = string.Empty;
        public string IndexCode { get; set; } = string.Empty;
        public string StrategyType { get; set; } = "CAP_BUFFER";
        public DateTime EffectiveDate { get; set; }
        public DateTime MaturityDate { get; set; }
        public decimal InitialSpot { get; set; }
        public decimal CapRate { get; set; }
        public decimal BufferRate { get; set; }
        public decimal CapStrike { get; set; }
        public decimal BufferStrike { get; set; }
        public int FirstRunId { get; set; }
    }
}
