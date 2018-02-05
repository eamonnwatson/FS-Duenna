using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;

namespace EW.Duenna.Rules
{
    internal class SimRateRule : IRule
    {
        public RuleResult ProcessRule(SimulatorData data)
        {
            var result = new RuleResult();

            if (data.Simulator.SimulationRate > 1)
            {
                result.Message = $"Simulator Rate Changed to {data.Simulator.SimulationRate}";
                result.Status = FlightStatus.INVALID;
            }

            return result;
        }
    }
}
