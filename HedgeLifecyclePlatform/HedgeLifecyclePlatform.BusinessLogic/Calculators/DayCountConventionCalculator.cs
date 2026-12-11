using log4net;
using HedgeLifecyclePlatform.Core;
using HedgeLifecyclePlatform.Core.Interfaces.Calculators;

namespace HedgeLifecyclePlatform.BusinessLogic.Calculators
{
    public class DayCountConventionCalculator : IDayCountConventionCalculator
    {
        private static ILog _log = LogCreator.GetLogger(typeof(DayCountConventionCalculator));

        public DayCountConventionCalculator() { }
    }
}
