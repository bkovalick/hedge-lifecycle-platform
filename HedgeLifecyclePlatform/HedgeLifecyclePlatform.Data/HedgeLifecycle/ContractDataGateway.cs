using log4net;
using HedgeLifecyclePlatform.Core;
using HedgeLifecyclePlatform.Core.Models;
using HedgeLifecyclePlatform.Core.Database;
using HedgeLifecyclePlatform.Core.Database.HedgeLifecycle;

namespace HedgeLifecyclePlatform.Data.HedgeLifecycle
{
    public class ContractDataGateway : GatewayBase, IContractDataGateway
    {
        private static ILog _log = LogCreator.GetLogger(typeof(ContractDataGateway));

        public ContractDataGateway(IHedgeLifecycleConnectionString connectionString)
            : base(connectionString.HedgeLifecycleConnectionString)
        {

        }

        /// <summary>Contracts that have a snapshot row on the given as-of date.</summary>
        public List<ContractDefinition> GetContractDefinitions(DateTime asOfDate)
        {
            const string sql = @"SELECT c.ContractId, c.PolicyNumber, c.IndexCode, c.StrategyType, c.EffectiveDate,
                        c.MaturityDate, c.InitialSpot, c.CapRate, c.BufferRate, c.InitialNotional
                        FROM [policy].[Contract] c
                        WHERE EXISTS (SELECT 1 FROM [policy].[ContractSnapshot] s
                                      WHERE s.ContractId = c.ContractId AND s.AsOfDate = @asOfDate)";

            _log.Info($"Loading contract definitions. AsOfDate={asOfDate:yyyy-MM-dd}");
            var definitions = GetFromDatabase<ContractDefinition>(sql, new { asOfDate = asOfDate.Date }).ToList();
            _log.Info($"Loaded {definitions.Count} records from Contract");
            return definitions;
        }

        public void SaveContractDefinitions(List<ContractDefinition> definitions)
        {
            _log.Info($"Saving {definitions.Count} records to Contract");
            if (definitions.Count > 0)
            {
                SaveDataBulkCopy(definitions, "[policy].[Contract]");
            }
        }
    }
}
