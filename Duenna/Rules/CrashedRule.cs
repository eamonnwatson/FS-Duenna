using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;

namespace EW.Duenna.Rules
{
    internal class CrashedRule : IRule
    {
        public RuleResult ProcessRule(FSData data, ILogger logger)
        {
            var result = new RuleResult();

            if (data.Simulator.IsCrashed)
            {
                result.Message = "CRASHED";
                result.Status = FlightStatus.INVALID;
            }

            return result;
        }
    }
}
