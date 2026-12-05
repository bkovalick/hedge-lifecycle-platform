
namespace HedgeLifecyclePlatform.Core.Models
{
    public enum HedgingStrategyType 
    {
        Unknown = 0,
        RILA
    }

    public class HedgingRunConfigRequest
    {
        public DateTime RunDate {  get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? AsOfDate { get; set; }
        public HedgingStrategyType StrategyType { get; set; }
        public string RequestId { get; set; }
        public string RequestedBy { get; set; }
        public int BatchSize { get; set; }
        public decimal GeneralAccountYield { get; set; }
        public decimal TargetSpreadRate { get; set; }
        public Dictionary<string, decimal> ClosingSpots { get; set; }

        public HedgingRunConfigRequest()
        {
            ClosingSpots = new Dictionary<string, decimal>();
        }
    }

    public class HedgingEngineContext
    {
        public HedgingRunConfigRequest ConfigRequest {  get; set; }
        public List<RILAContract> ExistingContracts { get; set; }
        public List<OptionTranche> ExistingTranches { get; set; }

        public HedgingEngineContext() 
        {
            ConfigRequest = new HedgingRunConfigRequest();
            ExistingContracts = new List<RILAContract>();
            ExistingTranches = new List<OptionTranche>();
        }
    }
}
