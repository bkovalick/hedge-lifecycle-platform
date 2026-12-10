namespace HedgeLifecyclePlatform.Core.Models
{
    /// <summary>Row in hedge.HedgingRun. RunId is an identity column assigned by the database.</summary>
    public sealed class HedgingRun
    {
        public int RunId { get; set; }
        /// <summary>The caller's request id (HedgingEngineResult.RunId), kept for tracing.</summary>
        public string? RequestId { get; set; }
        public DateTime RunDate { get; set; }
        public DateTime AsOfDate { get; set; }
        public string StrategyType { get; set; } = string.Empty;
        public decimal GeneralAccountYield { get; set; }
        public decimal TargetSpreadRate { get; set; }
        /// <summary>The official run this run netted against; null for the first run.</summary>
        public int? PriorRunId { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool IsOfficial { get; set; }
        public string? RequestedBy { get; set; }
        public DateTime StartedAtUtc { get; set; }
        public DateTime? CompletedAtUtc { get; set; }
    }
}
