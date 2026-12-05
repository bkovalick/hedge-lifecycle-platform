
namespace HedgeLifecyclePlatform.Core.Models
{
    public class OptionTranche
    {
        public string TrancheId { get; set; }
        public int Term => (MaturityDate - DateTime.Now).Days;
        public string Index { get; set; } = string.Empty;
        public DateTime MaturityDate { get; set; }
        public decimal? Notional { get; set; }
        public decimal? RefSpot { get; set; }
        public decimal? CapRate { get; set; }
        public decimal? BufferRate { get; set; }
        public decimal? CapStrike { get; set; }
        public decimal? BufferStrike { get; set; }
        public decimal? BondCost { get; set; }
        public decimal? OptionBudget { get; set; }
        public decimal? NettingNotional { get; set; }
        public decimal? InsuranceSpread => Notional - BondCost - OptionBudget;
        public bool IsActive { get; set; } = true;
    }
}
