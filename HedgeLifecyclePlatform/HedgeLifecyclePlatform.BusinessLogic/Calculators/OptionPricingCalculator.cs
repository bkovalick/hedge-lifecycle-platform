using log4net;
using HedgeLifecyclePlatform.Core;
using HedgeLifecyclePlatform.Core.Interfaces.Calculators;

namespace HedgeLifecyclePlatform.BusinessLogic.Calculators
{
    public class OptionPricingCalculator : IOptionPricingCalculator
    {
        private static ILog _log = LogCreator.GetLogger(typeof(OptionPricingCalculator));

        public OptionPricingCalculator() { }

    }
}
