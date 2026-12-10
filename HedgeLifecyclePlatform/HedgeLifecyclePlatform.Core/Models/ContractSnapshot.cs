namespace HedgeLifecyclePlatform.Core.Models
{
    /// <summary>Row in policy.ContractSnapshot: a contract's state on one as-of date.</summary>
    public sealed class ContractSnapshot
    {
        public DateTime AsOfDate { get; set; }
        public int ContractId { get; set; }
        public decimal NotionalAmount { get; set; }
        public bool IsActive { get; set; }
        /// <summary>SURRENDER, DEATH or MATURED when inactive; null while active.</summary>
        public string? StatusReason { get; set; }
    }
}
