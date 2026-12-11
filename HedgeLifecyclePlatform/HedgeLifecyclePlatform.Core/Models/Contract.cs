
namespace HedgeLifecyclePlatform.Core.Models
{
    /// <summary>
    /// Fields every contract type shares. Each product adds its own subtype (e.g. RILAContract),
    /// and each hedging engine picks its subtype out of the context with OfType.
    /// </summary>
    public abstract class Contract
    {
        public int ContractId { get; set; }
        public string PolicyNumber { get; set; } = string.Empty;
        public string IndexCode { get; set; } = string.Empty;
        public DateTime EffectiveDate { get; set; }
        public DateTime MaturityDate { get; set; }
        public decimal NotionalAmount { get; set; }
        public bool Active { get; set; } = true;
    }
}
