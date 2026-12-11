using log4net;
using HedgeLifecyclePlatform.Core;
using HedgeLifecyclePlatform.Core.Interfaces.Calculators;

namespace HedgeLifecyclePlatform.BusinessLogic.Calculators
{
    public class BondCostCalculator : IBondCostCalculator
    {
        private static ILog _log = LogCreator.GetLogger(typeof(BondCostCalculator));

        public BondCostCalculator() { }
    }
}
