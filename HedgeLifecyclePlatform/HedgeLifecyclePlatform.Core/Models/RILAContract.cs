
namespace HedgeLifecyclePlatform.Core.Models
{
    public class RILAContract : Contract
    {
        public string TrancheId { get; set; }
        public string Term { get; set; } = string.Empty;
        public string IndexCode { get; set; } = string.Empty;
        public DateTime EffectiveDate { get; set; }
        public DateTime MaturityDate {  get; set; }
        public decimal? InitialSpot { get; set; }
        public decimal? CapRate { get; set; }
        public decimal? BufferRate { get; set; }
        public bool Active { get; set; } = true;

        public RILAContract()
        {
        }
    }
}
