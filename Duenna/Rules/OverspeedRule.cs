using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;

namespace EW.Duenna.Rules
{
    class OverspeedRule : IRule
    {
        private Stopwatch osTimer;

        private bool osErrorShown;

        public OverspeedRule()
        {
            osTimer = new Stopwatch();
        }

        public RuleResult ProcessRule(FSData data, ILogger logger)
        {
            var result = new RuleResult();

            logger.LogIf(data.Aircraft.IsOverspeed && !osTimer.IsRunning, "Overspeed triggered", true);

            if (data.Aircraft.IsOverspeed && !osTimer.IsRunning)
                osTimer.Start();
            else if (!data.Aircraft.IsOverspeed && osTimer.IsRunning)
                osTimer.Stop();

            if (osTimer.Elapsed.TotalSeconds > data.Simulator.SimulatorVersion.OverspeedTimeLimit && !osErrorShown)
            {
                result.Message = "Overspeed Limit Exceeded";
                result.Status = FlightStatus.INVALID;
                result.BatonMessage = $"{data.Simulator.SimulatorVersion.OverspeedTimeLimit} Second Overspeed Limit Exceeded";
                osErrorShown = true;
            }

            return result;
        }
    }
}
