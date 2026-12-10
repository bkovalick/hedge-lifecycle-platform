using log4net;
using HedgeLifecyclePlatform.Core;
using HedgeLifecyclePlatform.Core.Models;
using HedgeLifecyclePlatform.Core.Interfaces.Engines;
using HedgeLifecyclePlatform.Core.Interfaces.Providers;
using HedgeLifecyclePlatform.Core.Interfaces.Orchestrators;

namespace HedgeLifecyclePlatform.BusinessLogic.Orchestrators
{
    public class PlatformOrchestrator : IPlatformOrchestrator
    {
        private static ILog _log = LogCreator.GetLogger(typeof(PlatformOrchestrator));
        private readonly Func<string, IHedgingEngine> _hedgingEngineFactory;
        private readonly IContractProvider _contractProvider;
        private readonly ITrancheProvider _trancheProvider;

        public PlatformOrchestrator(
            Func<string, IHedgingEngine> engineFactory,
            IContractProvider contractProvider,
            ITrancheProvider trancheProvider)
        {
            _hedgingEngineFactory = engineFactory;
            _contractProvider = contractProvider;
            _trancheProvider = trancheProvider;
            _log.Debug("PlatformOrchestrator created.");
        }

        public void Run()
        {
            _log.Info("Platform run starting.");
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                var context = BuildHedgingEngineContext();
                var request = context.ConfigRequest;
                var strategyType = request.StrategyType.ToString();

                _log.Info($"Run context built. RequestId={request.RequestId}, Strategy={strategyType}, " +
                          $"RunDate={request.RunDate:O}, AsOfDate={request.AsOfDate:O}, EffectiveDate={request.EffectiveDate:O}, " +
                          $"BatchSize={request.BatchSize}, Contracts={context.ExistingContracts.Count}, Tranches={context.ExistingTranches.Count}");

                _log.Debug($"Resolving hedging engine for strategy '{strategyType}'.");
                var engine = _hedgingEngineFactory(strategyType);

                if (engine == null)
                {
                    _log.Error($"No hedging engine resolved for strategy '{strategyType}'. RequestId={request.RequestId}");
                    throw new InvalidOperationException($"No hedging engine registered for strategy '{strategyType}'.");
                }

                _log.Info($"Running hedging engine {engine.GetType().Name}. RequestId={request.RequestId}");
                engine.RunHedgingEngine(context);

                _log.Info($"Platform run completed in {stopwatch.ElapsedMilliseconds} ms. RequestId={request.RequestId}");
            }
            catch (Exception ex)
            {
                _log.Error($"Platform run failed after {stopwatch.ElapsedMilliseconds} ms.", ex);
                throw;
            }
        }

        private HedgingEngineContext BuildHedgingEngineContext()
        {
            _log.Debug("Building hedging engine context.");

            var now = DateTime.Now;

            return new HedgingEngineContext
            {
                ConfigRequest = new HedgingRunConfigRequest
                {
                    RunDate = now,
                    AsOfDate = now,
                    EffectiveDate = now,
                    StrategyType = HedgingStrategyType.RILA,
                    RequestId = Guid.NewGuid().ToString(),
                    RequestedBy = nameof(PlatformOrchestrator),
                    BatchSize = 0,
                    GeneralAccountYield = 0m,
                    TargetSpreadRate = 0m,
                    ClosingSpots = new Dictionary<string, decimal>()
                },
                ExistingContracts = _contractProvider.GetContracts(now),
                ExistingTranches = _trancheProvider.GetExistingTranches(1) // placeholder for now, need to call hedging run datagateway to get runid.
            };
        }

    }
}