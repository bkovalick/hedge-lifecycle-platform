
namespace HedgeLifecyclePlatform.Core.Models
{
    public sealed class TrancheSnapshot
    {
        public int RunId { get; set; }
        public string TrancheId { get; set; }
        public decimal? Notional {  get; set; }
        public decimal? PriorNotional { get; set; }
        public decimal? NettingNotional { get; set; }
        public decimal? RefSpot { get; set; }
        public decimal? BondCost { get; set; }
        public decimal? OptionBudget { get; set; }
        public bool IsActive { get; set; }
        public int ContractCount { get; set; }

    }
}
