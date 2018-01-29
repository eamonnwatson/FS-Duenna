using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;

namespace EW.Duenna.Rules
{
    class PausedRule : IRule
    {
        private bool pausedActivated;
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
                pausedActivated = true;
                result.Message = "Paused is Activated";
                result.Status = failureStatus;
            }
            else
            {
                pausedActivated = false;
            }

            return result;
        }
    }
}
