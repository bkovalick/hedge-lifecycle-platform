
namespace HedgeLifecyclePlatform.Core.Database.HedgeLifecycle
{
    public interface IHedgingRunDataGateway
    {
        int? GetPriorRunId(DateTime runDate, string strategyType);
    }
}
