
namespace HedgeLifecyclePlatform.Core.Models
{
    public class RILAContract : Contract
    {
        public string TrancheId { get; set; } = string.Empty;
        public string Term { get; set; } = string.Empty;
        public decimal? InitialSpot { get; set; }
        public decimal? CapRate { get; set; }
        public decimal? BufferRate { get; set; }
    }
}
