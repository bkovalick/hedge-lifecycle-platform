using log4net;
using HedgeLifecyclePlatform.Core;
using HedgeLifecyclePlatform.Core.Models;
using HedgeLifecyclePlatform.Core.Database;
using HedgeLifecyclePlatform.Core.Database.HedgeLifecycle;

namespace HedgeLifecyclePlatform.Data.HedgeLifecycle
{
    public class TrancheSnapshotDataGateway : GatewayBase, ITrancheSnapshotDataGateway
    {
        private static ILog _log = LogCreator.GetLogger(typeof(TrancheSnapshotDataGateway));
        private string _sql = @"SELECT
                        RunId,
                        TrancheId,
                        Notional,
                        PriorNotional,
                        NettingNotional,
                        RefSpot,
                        BondCost,
                        OptionBudget,
                        IsActive,
                        ContractCount
                        FROM [hedge].[TrancheSnapshot]";

        public TrancheSnapshotDataGateway(IHedgeLifecycleConnectionString connectionString)
            : base(connectionString.HedgeLifecycleConnectionString)
        {

        }

        public List<TrancheSnapshot> GetTrancheSnapshot(int priorRunId)
        {
            _log.Info($"Loading tranche snapshot. PriorRunId={priorRunId}");
            var snapshot = GetFromDatabase<TrancheSnapshot>($"{_sql} WHERE RunId = @RunId", new { RunId = priorRunId }).ToList();
            _log.Info($"Loaded {snapshot.Count} records from TrancheSnapshot");
            return snapshot;
        }

        public void SaveTrancheSnapshot(List<TrancheSnapshot> snapshot)
        {
            _log.Info($"Saving {snapshot.Count} records to TrancheSnapshot");
            if (snapshot.Count > 0)
            {
                SaveDataBulkCopy(snapshot, "[hedge].[TrancheSnapshot]");
            }
        }
    }
}