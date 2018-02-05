using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;

namespace EW.Duenna.Rules
{
    internal class PausedRule : IRule
    {
        private FlightStatus failureStatus;

        public PausedRule(FlightStatus failureStatus)
        {
            this.failureStatus = failureStatus;
        }

        public RuleResult ProcessRule(SimulatorData data)
        {
            var result = new RuleResult();

            if (data.Simulator.IsPaused)
            {
                result.Message = "Paused is Activated";
                result.Status = failureStatus;
            }

            return result;
        }
    }
}
