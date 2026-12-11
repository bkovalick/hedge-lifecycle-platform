using Xunit;
using HedgeLifecyclePlatform.Core.Models;
using HedgeLifecyclePlatform.BusinessLogic.Engines;
using HedgeLifecyclePlatform.BusinessLogic.Tranche;

namespace HedgeLifecyclePlatform.UnitTests.Engines
{
    /// <summary>
    /// Netting of rebuilt tranches against the prior run, with a focus on tranches that
    /// lose all their contracts (closing) or reach maturity (maturing).
    /// </summary>
    public class RILAHedgingEngineNettingTests
    {
        private static readonly DateTime RunDate = new(2026, 12, 7);
        private static readonly DateTime IssueDate = new(2025, 1, 15);
        private static readonly DateTime FutureMaturity = new(2031, 1, 15);
        private const decimal InitialSpot = 5900m;

        private readonly RILAHedgingEngine _engine = new(new TrancheBuilder());

        // ---- Closing: all contracts gone before maturity ----

        [Fact]
        public void Closing_AllContractsSurrendered_EmitsZeroNotionalRowThatUnwindsPriorNotional()
        {
            var prior = PriorTranche("CLOSED", FutureMaturity, 250_000m);

            var result = Run(contracts: [], prior: [prior]);

            var row = Assert.Single(result.RebuiltTranches);
            Assert.Equal("CLOSED", row.TrancheId);
            Assert.Equal(0m, row.Notional);
            Assert.Equal(-250_000m, row.NettingNotional);
            Assert.False(row.IsActive);
            Assert.Equal(FutureMaturity, row.MaturityDate);
        }

        [Fact]
        public void Closing_InactiveContractsAreTreatedAsGone()
        {
            var contract = Contract(FutureMaturity, 1_000_000m);
            var first = Assert.Single(Run([contract], prior: []).RebuiltTranches);

            contract.Active = false;
            var result = Run([contract], prior: [first]);

            var row = Assert.Single(result.RebuiltTranches);
            Assert.Equal(first.TrancheId, row.TrancheId);
            Assert.Equal(0m, row.Notional);
            Assert.Equal(-1_000_000m, row.NettingNotional);
            Assert.False(row.IsActive);
        }

        [Fact]
        public void Closing_KeepsPriorTrancheTermsSoDownstreamCanIdentifyTheTrade()
        {
            var prior = PriorTranche("CLOSED", FutureMaturity, 250_000m);
            prior.CapStrike = 6608m;
            prior.BufferStrike = 5310m;

            var row = Assert.Single(Run(contracts: [], prior: [prior]).RebuiltTranches);

            Assert.Equal(InitialSpot, row.InitialSpot);
            Assert.Equal(6608m, row.CapStrike);
            Assert.Equal(5310m, row.BufferStrike);
            Assert.Equal("SPX", row.Index);
        }

        [Fact]
        public void Closing_DoesNotMutateThePriorRunsTranche()
        {
            var prior = PriorTranche("CLOSED", FutureMaturity, 250_000m);

            Run(contracts: [], prior: [prior]);

            Assert.Equal(250_000m, prior.Notional);
            Assert.True(prior.IsActive);
            Assert.Null(prior.NettingNotional);
        }

        [Fact]
        public void Closing_DuplicatePriorRowsAreSummedIntoOneUnwind()
        {
            var priorA = PriorTranche("CLOSED", FutureMaturity, 100_000m);
            var priorB = PriorTranche("CLOSED", FutureMaturity, 150_000m);

            var row = Assert.Single(Run(contracts: [], prior: [priorA, priorB]).RebuiltTranches);

            Assert.Equal(-250_000m, row.NettingNotional);
        }

        [Fact]
        public void Closing_PriorRowAlreadyFlatIsNotReportedAgain()
        {
            var alreadyClosed = PriorTranche("CLOSED", FutureMaturity, 0m);
            alreadyClosed.IsActive = false;

            var result = Run(contracts: [], prior: [alreadyClosed]);

            Assert.Empty(result.RebuiltTranches);
        }

        [Fact]
        public void Closing_IsReportedOnceAcrossConsecutiveRuns()
        {
            var day1 = Run(contracts: [], prior: [PriorTranche("CLOSED", FutureMaturity, 250_000m)]);
            var day2 = Run(contracts: [], prior: day1.RebuiltTranches);

            Assert.Single(day1.RebuiltTranches);
            Assert.Empty(day2.RebuiltTranches);
        }

        [Fact]
        public void Closing_PartialSurrenderNetsTheDifferenceAndStaysActive()
        {
            var keep = Contract(FutureMaturity, 600_000m);
            var surrender = Contract(FutureMaturity, 400_000m);
            var day1 = Assert.Single(Run([keep, surrender], prior: []).RebuiltTranches);

            surrender.Active = false;
            var day2 = Assert.Single(Run([keep, surrender], prior: [day1]).RebuiltTranches);

            Assert.Equal(day1.TrancheId, day2.TrancheId);
            Assert.Equal(600_000m, day2.Notional);
            Assert.Equal(-400_000m, day2.NettingNotional);
            Assert.True(day2.IsActive);
        }

        // ---- Maturing ----

        [Fact]
        public void Maturing_PriorTrancheMaturingOnRunDate_NetsOutPriorNotional()
        {
            var prior = PriorTranche("MATURED", RunDate, 300_000m);

            var row = Assert.Single(Run(contracts: [], prior: [prior]).RebuiltTranches);

            Assert.Equal(0m, row.Notional);
            Assert.Equal(-300_000m, row.NettingNotional);
            Assert.False(row.IsActive);
            Assert.True(row.MaturityDate <= RunDate);
        }

        [Fact]
        public void Maturing_PriorTranchePastMaturity_NetsOutPriorNotional()
        {
            var prior = PriorTranche("MATURED", RunDate.AddDays(-3), 300_000m);

            var row = Assert.Single(Run(contracts: [], prior: [prior]).RebuiltTranches);

            Assert.Equal(-300_000m, row.NettingNotional);
            Assert.True(row.MaturityDate < RunDate);
        }

        [Fact]
        public void Maturing_ContractsStillActiveOnMaturityDate_TrancheIsRebuiltWithNoNetting()
        {
            var contract = Contract(RunDate, 500_000m);
            var day1 = Assert.Single(Run([contract], prior: []).RebuiltTranches);

            var row = Assert.Single(Run([contract], prior: [day1]).RebuiltTranches);

            Assert.True(row.IsActive);
            Assert.Equal(500_000m, row.Notional);
            Assert.Equal(0m, row.NettingNotional);
            Assert.Equal(0, row.GetTermDays(RunDate));
        }

        [Fact]
        public void Maturing_IsReportedOnceAcrossConsecutiveRuns()
        {
            var day1 = Run(contracts: [], prior: [PriorTranche("MATURED", RunDate, 300_000m)]);
            var day2 = Run(contracts: [], prior: day1.RebuiltTranches);

            Assert.Single(day1.RebuiltTranches);
            Assert.Empty(day2.RebuiltTranches);
        }

        // ---- Mixed book ----

        [Fact]
        public void MixedBook_LiveClosingAndMaturingTranchesAllAppearInOneList()
        {
            var live = Contract(FutureMaturity, 1_000_000m);
            var liveTranche = Assert.Single(Run([live], prior: []).RebuiltTranches);
            var closing = PriorTranche("CLOSED", FutureMaturity.AddYears(-2), 250_000m);
            var maturing = PriorTranche("MATURED", RunDate, 300_000m);

            var result = Run([live], prior: [liveTranche, closing, maturing]);

            Assert.Equal(3, result.RebuiltTranches.Count);
            var byId = result.RebuiltTranches.ToDictionary(t => t.TrancheId);
            Assert.Equal(0m, byId[liveTranche.TrancheId].NettingNotional);
            Assert.True(byId[liveTranche.TrancheId].IsActive);
            Assert.Equal(-250_000m, byId["CLOSED"].NettingNotional);
            Assert.Equal(-300_000m, byId["MATURED"].NettingNotional);
            Assert.Equal(HedgingRunStatus.Succeeded, result.Status);
            Assert.Equal(3, result.Metrics.RebuiltTrancheCount);
            Assert.Equal(3, result.Metrics.InputTrancheCount);
        }

        [Fact]
        public void PriorTrancheWithoutId_IsExcludedWithWarning()
        {
            var noId = PriorTranche(" ", FutureMaturity, 250_000m);

            var result = Run(contracts: [], prior: [noId]);

            Assert.Empty(result.RebuiltTranches);
            Assert.Equal(HedgingRunStatus.SucceededWithWarnings, result.Status);
            Assert.Contains(result.Warnings, w => w.Contains("no TrancheId"));
        }

        // ---- Contract types ----

        [Fact]
        public void UnsupportedContractType_IsSkippedWithWarning()
        {
            var rila = Contract(FutureMaturity, 1_000_000m);
            var other = new OtherContract { IndexCode = "SPX", MaturityDate = FutureMaturity, NotionalAmount = 500_000m };

            var result = Run([rila, other], prior: []);

            var row = Assert.Single(result.RebuiltTranches);
            Assert.Equal(1_000_000m, row.Notional);
            Assert.Equal(HedgingRunStatus.SucceededWithWarnings, result.Status);
            Assert.Contains(result.Warnings, w => w.Contains("OtherContract=1"));
        }

        private sealed class OtherContract : Contract { }

        // ---- Helpers ----

        private HedgingEngineResult Run(List<Contract> contracts, List<OptionTranche> prior)
        {
            var context = new HedgingEngineContext
            {
                ConfigRequest = new HedgingRunConfigRequest
                {
                    RunDate = RunDate,
                    GeneralAccountYield = 0.05m,
                    TargetSpreadRate = 0.02m,
                    ClosingSpots = new Dictionary<string, decimal> { ["SPX"] = 6800m }
                },
                ExistingContracts = contracts,
                ExistingTranches = prior
            };
            return _engine.RunHedgingEngine(context);
        }

        private static RILAContract Contract(DateTime maturity, decimal notional) => new()
        {
            IndexCode = "SPX",
            EffectiveDate = IssueDate,
            MaturityDate = maturity,
            CapRate = 0.12m,
            BufferRate = 0.10m,
            InitialSpot = InitialSpot,
            NotionalAmount = notional,
            Active = true
        };

        private static OptionTranche PriorTranche(string id, DateTime maturity, decimal notional) => new()
        {
            TrancheId = id,
            Index = "SPX",
            EffectiveDate = IssueDate,
            MaturityDate = maturity,
            Notional = notional,
            InitialSpot = InitialSpot,
            CapRate = 0.12m,
            BufferRate = 0.10m,
            IsActive = true
        };
    }
}
