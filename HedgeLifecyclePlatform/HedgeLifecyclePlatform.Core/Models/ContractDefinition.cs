namespace HedgeLifecyclePlatform.Core.Models
{
    /// <summary>Row in policy.Contract: terms fixed at issue.</summary>
    public sealed class ContractDefinition
    {
        public int ContractId { get; set; }
        public string PolicyNumber { get; set; } = string.Empty;
        public string IndexCode { get; set; } = string.Empty;
        public string StrategyType { get; set; } = "CAP_BUFFER";
        public DateTime EffectiveDate { get; set; }
        public DateTime MaturityDate { get; set; }
        public decimal InitialSpot { get; set; }
        public decimal? CapRate { get; set; }
        public decimal? BufferRate { get; set; }
        public decimal InitialNotional { get; set; }
    }
}
