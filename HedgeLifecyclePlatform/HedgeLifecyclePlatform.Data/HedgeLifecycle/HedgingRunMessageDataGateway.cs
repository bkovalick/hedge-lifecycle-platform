using log4net;
using HedgeLifecyclePlatform.Core;
using HedgeLifecyclePlatform.Core.Models;
using HedgeLifecyclePlatform.Core.Database;
using HedgeLifecyclePlatform.Core.Database.HedgeLifecycle;

namespace HedgeLifecyclePlatform.Data.HedgeLifecycle
{
    public class HedgingRunMessageDataGateway : GatewayBase, IHedgingRunMessageDataGateway
    {
        private static ILog _log = LogCreator.GetLogger(typeof(HedgingRunMessageDataGateway));

        public HedgingRunMessageDataGateway(IHedgeLifecycleConnectionString connectionString)
            : base(connectionString.HedgeLifecycleConnectionString)
        {

        }

        public List<HedgingRunMessage> GetHedgingRunMessages(int runId)
        {
            const string sql = @"SELECT RunId, Seq, Severity, Message
                        FROM [hedge].[HedgingRunMessage]
                        WHERE RunId = @runId
                        ORDER BY Seq";

            var messages = GetFromDatabase<HedgingRunMessage>(sql, new { runId }).ToList();
            _log.Info($"Loaded {messages.Count} records from HedgingRunMessage. RunId={runId}");
            return messages;
        }

        public void SaveHedgingRunMessages(List<HedgingRunMessage> messages)
        {
            _log.Info($"Saving {messages.Count} records to HedgingRunMessage");
            if (messages.Count > 0)
            {
                SaveDataBulkCopy(messages, "[hedge].[HedgingRunMessage]");
            }
        }
    }
}