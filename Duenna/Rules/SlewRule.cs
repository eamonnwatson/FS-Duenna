using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna.Rules
{
    class SlewRule : IRule
    {
        private bool slewActivated;
        
        public RuleResult ProcessRule(SimulatorData data)
        {
            var result = new RuleResult();

            if (data.Simulator.IsSlew)
            {
                slewActivated = true;
                result.Message = "Slew is Activated";
                result.Status = FlightStatus.INVALID;
            }
            else
            {
                slewActivated = false;
            }

            return result;
        }
    }
}
