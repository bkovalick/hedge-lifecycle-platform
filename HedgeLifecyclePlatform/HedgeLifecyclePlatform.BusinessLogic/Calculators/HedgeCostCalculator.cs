using log4net;
using HedgeLifecyclePlatform.Core;
using HedgeLifecyclePlatform.Core.Interfaces.Calculators;

namespace HedgeLifecyclePlatform.BusinessLogic.Calculators
{
    public class HedgeCostCalculator : IHedgeCostCalculator
    {
        private static ILog _log = LogCreator.GetLogger(typeof(HedgeCostCalculator));

        public HedgeCostCalculator() { }

    }
}
