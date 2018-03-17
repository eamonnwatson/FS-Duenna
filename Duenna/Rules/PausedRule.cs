using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;

namespace EW.Duenna.Rules
{
    internal class PausedRule : IRule
    {

        public RuleResult ProcessRule(FSData data, ILogger logger)
        {
            var result = new RuleResult();

            if (data.Simulator.IsPaused)
            {
                result.Message = "Paused is Activated";
                result.Status = FlightStatus.INVALID;
            }

            return result;
        }
    }
}
