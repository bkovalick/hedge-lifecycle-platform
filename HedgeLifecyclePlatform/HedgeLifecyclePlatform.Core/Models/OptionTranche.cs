
namespace HedgeLifecyclePlatform.Core.Models
{
    public class OptionTranche
    {
        public string TrancheId { get; set; }
        public string Index { get; set; } = string.Empty;
        public DateTime EffectiveDate { get; set; }
        public DateTime MaturityDate { get; set; }
        public decimal? Notional { get; set; }

        /// <summary>
        /// Index level on the tranche's effective date. Static for the life of the tranche;
        /// every strike is set from it.
        /// </summary>
        public decimal? InitialSpot { get; set; }

        /// <summary>
        /// Index closing level on the run date. Market data for valuation only; never used
        /// for strikes or for matching tranches between runs. Null when no closing spot was supplied.
        /// </summary>
        public decimal? RefSpot { get; set; }

        public decimal? CapRate { get; set; }
        public decimal? BufferRate { get; set; }
        public decimal? CapStrike { get; set; }
        public decimal? BufferStrike { get; set; }
        public decimal? BondCost { get; set; }
        public decimal? OptionBudget { get; set; }
        public int ContractCount { get; set; }
        public decimal? PriorNotional { get; set; }
        public decimal? NettingNotional { get; set; }
        public decimal? InsuranceSpread => Notional - BondCost - OptionBudget;
        public bool IsActive { get; set; } = true;

        /// <summary>Calendar days remaining to maturity as of the given date.</summary>
        public int GetTermDays(DateTime asOfDate) => (MaturityDate.Date - asOfDate.Date).Days;

        public OptionTranche Clone() => (OptionTranche)MemberwiseClone();
    }
}
