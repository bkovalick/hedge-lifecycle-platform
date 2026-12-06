using log4net;
using Autofac;
using System.Diagnostics;
using HedgeLifecyclePlatform.Core;
using HedgeLifecyclePlatform.CompositionRoot;
using HedgeLifecyclePlatform.Core.Interfaces.Orchestrators;

namespace HedgeLifecyclePlatform
{
    public class Program
    {
        private static IContainer? _container;
        private static ILog _log = LogCreator.GetLogger(typeof(Program));

        public static void Main(string[] args)
        {
            var stopwatch = Stopwatch.StartNew();
            _container = BuildContainer();
            try
            {
                _log.Info("Application started.");
                var orchestrator = _container.Resolve<IPlatformOrchestrator>();
                orchestrator.Run();
                _log.Info("Application finished.");
            }
            catch (Exception ex) 
            {
                _log.Error($"An error occurred while running the application", ex);
            }
            finally
            {
                stopwatch.Stop();
                _log.Info($"Application finished in {stopwatch.Elapsed}.");
            }

        }

        private static IContainer BuildContainer()
        {
            var bootstrapper = new ContainerBootstrapper();
            return bootstrapper.GetContainer();
        }
    }
}