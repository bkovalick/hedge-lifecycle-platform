using log4net;
using HedgeLifecyclePlatform.Core;
using HedgeLifecyclePlatform.Core.Models;
using HedgeLifecyclePlatform.Core.Database;
using HedgeLifecyclePlatform.Core.Database.HedgeLifecycle;

namespace HedgeLifecyclePlatform.Data.HedgeLifecycle
{
    public class TrancheDataGateway : GatewayBase, ITrancheDataGateway
    {
        private static ILog _log = LogCreator.GetLogger(typeof(TrancheDataGateway));

        public TrancheDataGateway(IHedgeLifecycleConnectionString connectionString)
            : base(connectionString.HedgeLifecycleConnectionString)
        {
            
        }
        
        public List<TrancheDefinition> GetTrancheDefinitionsForRun(int runId)
        {
            const string sql = @"
        SELECT t.TrancheId, t.IndexCode, t.StrategyType, t.EffectiveDate, t.MaturityDate,
               t.InitialSpot, t.CapRate, t.BufferRate, t.CapStrike, t.BufferStrike, t.FirstRunId
        FROM [hedge].[Tranche] t
        WHERE EXISTS (SELECT 1 FROM [hedge].[TrancheSnapshot] s
                      WHERE s.TrancheId = t.TrancheId AND s.RunId = @runId)";

            _log.Info($"Loading tranche definitions. RunId={runId}");
            var definitions = GetFromDatabase<TrancheDefinition>(sql, new { runId }).ToList();
            _log.Info($"Loaded {definitions.Count} records from Tranche");
            return definitions;
        }
        
        public List<string> GetExistingTrancheIds(IEnumerable<string> trancheIds) 
        {
            const string sql = @"SELECT TrancheId FROM [hedge].[Tranche] WHERE TrancheId in @trancheIds";

            var ids = GetFromDatabase<string>(sql, new { trancheIds = trancheIds.Distinct().ToList() }).ToList();
            _log.Info($"Found {ids.Count} existing tranche ids");
            return ids;
        }

        public void SaveTrancheDefinitions(List<TrancheDefinition> definitions)
        {
            _log.Info($"Saving {definitions.Count} records to Tranche");
            if (definitions.Count > 0) {
                SaveDataBulkCopy(definitions, "[hedge].[Tranche]");
            }
        }
    }
}