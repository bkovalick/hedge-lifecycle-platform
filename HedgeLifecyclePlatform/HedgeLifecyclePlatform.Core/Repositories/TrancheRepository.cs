using log4net;
using HedgeLifecyclePlatform.Core.Models;
using HedgeLifecyclePlatform.Core.Interfaces.Repositories;
using HedgeLifecyclePlatform.Core.Database.HedgeLifecycle;

namespace HedgeLifecyclePlatform.Core.Repositories
{
    public class TrancheRepository : ITrancheRepository
    {
        private static ILog _log = LogCreator.GetLogger(typeof(TrancheRepository));
        private readonly ITrancheDataGateway _trancheGateway;
        private readonly ITrancheSnapshotDataGateway _snapshotGateway;

        public TrancheRepository(
            ITrancheDataGateway trancheGateway, 
            ITrancheSnapshotDataGateway snapshotGateway)
        {
            _trancheGateway = trancheGateway;
            _snapshotGateway = snapshotGateway;
        }

        public List<OptionTranche> GetTranches(int runId)
        {
            var snapshots = _snapshotGateway.GetTrancheSnapshot(runId)
                .Where(s => s.Notional is not null and not 0m);
            var definitions = _trancheGateway.GetTrancheDefinitionsForRun(runId)
                .ToDictionary(d => d.TrancheId);

            return snapshots.Select(s =>
            {
                if (!definitions.TryGetValue(s.TrancheId, out var d))
                {
                    _log.Error($"Snapshot for run {runId} references unknown tranche '{s.TrancheId}'.");
                    throw new InvalidOperationException($"Snapshot for run {runId} references unknown tranche '{s.TrancheId}'.");
                }

                return new OptionTranche
                {
                    TrancheId = d.TrancheId,
                    Index = d.IndexCode,
                    EffectiveDate = d.EffectiveDate,
                    MaturityDate = d.MaturityDate,
                    InitialSpot = d.InitialSpot,
                    CapRate = d.CapRate,
                    BufferRate = d.BufferRate,
                    CapStrike = d.CapStrike,
                    BufferStrike = d.BufferStrike,
                    Notional = s.Notional,
                    NettingNotional = s.NettingNotional,
                    RefSpot = s.RefSpot,
                    BondCost = s.BondCost,
                    OptionBudget = s.OptionBudget,
                    IsActive = s.IsActive
                };
            }).ToList();
        }

        public void SaveTranches(int runId, List<OptionTranche> tranches)
        {
            var existing = _trancheGateway.GetExistingTrancheIds(tranches.Select(t => t.TrancheId)).ToHashSet();

            var newDefinitions = tranches.Where(t => !existing.Contains(t.TrancheId))
                .Select(t => ToDefinition(t, runId)).ToList();
            var snapshots = tranches.Select(t => ToSnapshot(t, runId)).ToList();
            _log.Info($"Saving tranches. RunId={runId}, Tranches={tranches.Count}, NewDefinitions={newDefinitions.Count}");

            _trancheGateway.SaveTrancheDefinitions(newDefinitions);
            _snapshotGateway.SaveTrancheSnapshot(snapshots);
        }

        private static TrancheDefinition ToDefinition(OptionTranche t, int runId) => new()
        {
            TrancheId = t.TrancheId,
            IndexCode = t.Index,
            EffectiveDate = t.EffectiveDate,
            MaturityDate = t.MaturityDate,
            InitialSpot = t.InitialSpot ?? throw Missing(t, nameof(t.InitialSpot)),
            CapRate = t.CapRate ?? 0m,
            BufferRate = t.BufferRate ?? 0m,
            CapStrike = t.CapStrike ?? throw Missing(t, nameof(t.CapStrike)),
            BufferStrike = t.BufferStrike ?? throw Missing(t, nameof(t.BufferStrike)),
            FirstRunId = runId
        };

        private static TrancheSnapshot ToSnapshot(OptionTranche t, int runId) => new()
        {
            RunId = runId,
            TrancheId = t.TrancheId,
            Notional = t.Notional ?? 0m,
            PriorNotional = t.PriorNotional ?? 0m,
            NettingNotional = t.NettingNotional ?? 0m,
            RefSpot = t.RefSpot,
            BondCost = t.BondCost,
            OptionBudget = t.OptionBudget,
            IsActive = t.IsActive,
            ContractCount = t.ContractCount
        };

        private static InvalidOperationException Missing(OptionTranche t, string field) =>
            new($"Tranche '{t.TrancheId}' has no {field}; cannot save its definition.");
    }
}