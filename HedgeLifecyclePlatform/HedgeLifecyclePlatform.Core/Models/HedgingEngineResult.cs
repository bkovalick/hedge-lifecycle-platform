
namespace HedgeLifecyclePlatform.Core.Models
{
    public class HedgingEngineMetrics
    {
        public int InputContractCount { get; set; }
        public int InputTrancheCount { get; set; }
        public int ActiveContractCount { get; set; }
        public int RebuiltTrancheCount { get; set; }
    }

    public enum HedgingRunStatus
    {
        Unknown = 0,
        Succeeded,
        SucceededWithWarnings,
        Failed
    }

    public class HedgingEngineResult
    {
        public string RunId { get; set; }
        public DateTime StartedAtUtc {  get; set; }
        public DateTime CompletedAtUtc {  get; set; }
        public HedgingRunStatus Status { get; set; }
        public string Strategy {  get; set; }
        public HedgingRunConfigRequest ConfigRequest { get; set; }
        public List<RILAContract> Contracts { get; set; }
        public List<OptionTranche> ExistingTranches { get; set; }
        public List<OptionTranche> RebuiltTranches { get; set; }
        public List<string> Warnings { get; set; }
        public List<string> Messages { get; set; }
        public HedgingEngineMetrics Metrics { get; set; }
        public bool IsSuccessful => Status == HedgingRunStatus.Succeeded || Status == HedgingRunStatus.SucceededWithWarnings;
        
        public HedgingEngineResult()
        {
            RunId = Guid.NewGuid().ToString();
            Strategy = string.Empty;
            ConfigRequest = new HedgingRunConfigRequest();
            Contracts = new List<RILAContract>();
            ExistingTranches = new List<OptionTranche>();
            RebuiltTranches = new List<OptionTranche>();
            Warnings = new List<string>();
            Messages = new List<string>();
            Metrics = new HedgingEngineMetrics();
        }
        
        public void RecalculateMetrics()
        {
            Metrics.ActiveContractCount = Contracts.Count(c => c.Active);
            Metrics.InputTrancheCount = ExistingTranches.Count;
            Metrics.RebuiltTrancheCount = RebuiltTranches.Count;
        }
    }


}
