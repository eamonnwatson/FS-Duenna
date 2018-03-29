using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;

namespace EW.Duenna.Rules
{
    internal class ReadyRule : IRule
    {
        public RuleResult ProcessRule(FSData data, ILogger logger)
        {
            var result = new RuleResult();

            if (!data.Simulator.IsReady)
            {
                result.Message = "Simulator is not ready";
                result.Status = FlightStatus.INVALID;
            }

            return result;
        }
    }
}
