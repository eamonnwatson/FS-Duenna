using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;

namespace EW.Duenna.Rules
{
    internal class CrashedRule : IRule
    {
        public RuleResult ProcessRule(SimulatorData data)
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
