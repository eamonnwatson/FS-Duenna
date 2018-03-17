using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna.Rules
{
    internal class SlewRule : IRule
    {
        private bool slewActivated;

        public RuleResult ProcessRule(FSData data, ILogger logger)
        {
            var result = new RuleResult();

            if (data.Simulator.IsSlew && !slewActivated)
            {
                slewActivated = true;
                result.BatonMessage = "Slew was activated";
            }
            else if (!data.Simulator.IsSlew && slewActivated)
                slewActivated = false;
            

            if (data.Simulator.IsSlew)
            {
                result.Message = "Slew is Activated";
                result.Status = FlightStatus.INVALID;
            }
     
            return result;
        }
    }
}
