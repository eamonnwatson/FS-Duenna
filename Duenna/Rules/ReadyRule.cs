using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;

namespace EW.Duenna.Rules
{
    internal class ReadyRule : IRule
    {
        public RuleResult ProcessRule(SimulatorData data)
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
