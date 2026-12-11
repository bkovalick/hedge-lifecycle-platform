namespace HedgeLifecyclePlatform.Core.Models
{
    /// <summary>Row in hedge.HedgingRunMessage: one message or warning from a run.</summary>
    public sealed class HedgingRunMessage
    {
        public int RunId { get; set; }
        public int Seq { get; set; }
        /// <summary>INFO or WARN.</summary>
        public string Severity { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
