using log4net;
using HedgeLifecyclePlatform.Core;
using HedgeLifecyclePlatform.Core.Models;
using HedgeLifecyclePlatform.Core.Database;
using HedgeLifecyclePlatform.Core.Database.HedgeLifecycle;

namespace HedgeLifecyclePlatform.Data.HedgeLifecycle
{
    public class ContractSnapshotDataGateway : GatewayBase, IContractSnapshotDataGateway
    {
        private static ILog _log = LogCreator.GetLogger(typeof(ContractSnapshotDataGateway));

        public ContractSnapshotDataGateway(IHedgeLifecycleConnectionString connectionString)
            : base(connectionString.HedgeLifecycleConnectionString)
        {

        }

        public List<ContractSnapshot> GetContractSnapshot(DateTime asOfDate)
        {
            const string sql = @"SELECT AsOfDate, ContractId, NotionalAmount, IsActive, StatusReason
                        FROM [policy].[ContractSnapshot]
                        WHERE AsOfDate = @asOfDate";

            _log.Info($"Loading contract snapshot. AsOfDate={asOfDate:yyyy-MM-dd}");
            var snapshot = GetFromDatabase<ContractSnapshot>(sql, new { asOfDate = asOfDate.Date }).ToList();
            _log.Info($"Loaded {snapshot.Count} records from ContractSnapshot");
            return snapshot;
        }

        public void SaveContractSnapshot(List<ContractSnapshot> snapshot)
        {
            _log.Info($"Saving {snapshot.Count} records to ContractSnapshot");
            if (snapshot.Count > 0)
            {
                SaveDataBulkCopy(snapshot, "[policy].[ContractSnapshot]");
            }
        }
    }
}
