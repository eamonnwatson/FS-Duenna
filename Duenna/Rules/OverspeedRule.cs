using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;

namespace EW.Duenna.Rules
{
    class OverspeedRule : IRule
    {
        private const double MACH_LIMIT = 1.05;
        private const int OVERSPEED_TIME_LIMIT = 90;

        private Stopwatch machTimer;
        private Stopwatch osTimer;

        public OverspeedRule()
        {
            machTimer = new Stopwatch();
            osTimer = new Stopwatch();
        }
        public RuleResult ProcessRule(SimulatorData data)
        {
            var result = new RuleResult();

            if (data.Aircraft.Mach.TotalMACH > MACH_LIMIT && !machTimer.IsRunning)
                machTimer.Start();
            else if (data.Aircraft.Mach.TotalMACH <= MACH_LIMIT && machTimer.IsRunning)
            {
                result.BatonMessage = $"Mach Limit Exceeded for {machTimer.Elapsed.TotalSeconds:N0}";
                machTimer.Stop();
            }

            if (data.Aircraft.IsOverspeed && !osTimer.IsRunning)
                osTimer.Start();
            else if (!data.Aircraft.IsOverspeed && osTimer.IsRunning)
                osTimer.Stop();

            if (osTimer.Elapsed.TotalSeconds >= OVERSPEED_TIME_LIMIT)
            {
                result.Message = "Overspeed Limit Exceeded";
                result.Status = FlightStatus.INVALID;
            }

            if (data.Aircraft.Mach.TotalMACH > MACH_LIMIT)
            {
                result.Message = "Mach Limit Exceeded";
                result.Status = FlightStatus.INVALID;
            }

            return result;
        }
    }
}
