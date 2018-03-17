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
    class MachRule : IRule
    {
        private const double MACH_LIMIT = 1.05;

        private Stopwatch machTimer;
        private bool machErrorShown;

        public MachRule()
        {
            machTimer = new Stopwatch();
        }

        public RuleResult ProcessRule(FSData data, ILogger logger)
        {
            var result = new RuleResult();

            if (data.Aircraft.Mach.TotalMACH > MACH_LIMIT && !machTimer.IsRunning)
                machTimer.Start();
            else if (data.Aircraft.Mach.TotalMACH <= MACH_LIMIT && machTimer.IsRunning)
            {
                result.BatonMessage = $"Mach Limit Exceeded for {machTimer.Elapsed.TotalSeconds:N0}";
                machTimer.Stop();
            }

            if (data.Aircraft.Mach.TotalMACH > MACH_LIMIT && !machErrorShown)
            {
                result.Message = "Mach Limit Exceeded";
                result.BatonMessage = $"Mach {MACH_LIMIT:0.00} Exceeded";
                result.Status = FlightStatus.INVALID;
                machErrorShown = true;
            }

            return result;
        }
    }
}
