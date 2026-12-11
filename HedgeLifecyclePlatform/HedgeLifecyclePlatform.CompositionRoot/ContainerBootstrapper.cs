using Autofac;
using HedgeLifecyclePlatform.Core.Repositories;
using HedgeLifecyclePlatform.Data.HedgeLifecycle;
using HedgeLifecyclePlatform.BusinessLogic.Engines;
using HedgeLifecyclePlatform.Core.Interfaces.Engines;

namespace HedgeLifecyclePlatform.CompositionRoot
{
    public class ContainerBootstrapper : IDisposable
    {
        private readonly IContainer _container;

        public ContainerBootstrapper() 
        {
            var builder = new ContainerBuilder();

            builder.RegisterAssemblyTypes(typeof(HedgingEngine).Assembly)
                .AsImplementedInterfaces();

            builder.RegisterAssemblyTypes(typeof(ContractRepository).Assembly)
                .AsImplementedInterfaces();

            builder.RegisterAssemblyTypes(typeof(TrancheDataGateway).Assembly)
                .AsImplementedInterfaces();

            builder.Register(ctx =>
            {
                var engines = ctx.Resolve<IEnumerable<IHedgingEngine>>().ToList();
                return new Func<string, IHedgingEngine>(engineName =>
                {
                    var match = engines.FirstOrDefault(c => 
                        string.Equals(c.GetType().Name, engineName + "HedgingEngine", StringComparison.OrdinalIgnoreCase));

                    if (match != null)
                    {
                        return match;
                    }

                    throw new InvalidOperationException(
                        $"No hedging engine found for '{engineName}'. " +
                        $"Registered engines: {string.Join(", ", engines.Select(c => c.GetType().Name))}");
                });
            });

            _container = builder.Build();
        }

        public void Dispose()
        {
            if (_container != null) 
            {
                _container.Dispose();
            }
        }

        public IContainer GetContainer()
        {
            return _container;
        }
    }
}
