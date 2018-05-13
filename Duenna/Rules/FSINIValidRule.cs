using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;
using System;

namespace EW.Duenna.Rules
{
    internal class FSINIValidRule : IRule
    {
        public RuleResult ProcessRule(FSData data, ILogger logger)
        {
            data.Simulator.SimulatorVersion.SimulatorConfig.Parse();
         
            var result = new RuleResult();

            if (!data.Simulator.SimulatorVersion.SimulatorConfig.IsValid)
            {
                result.Message = "FS INI Invalid" + Environment.NewLine + data.Simulator.SimulatorVersion.SimulatorConfig.Message;
                result.Status = FlightStatus.CAUTION;
            }

            return result;
        }
    }

    internal class RunningFSINIValidRule : IRule
    {
        private bool ran = false;

        public RuleResult ProcessRule(FSData data, ILogger logger)
        {
            var result = new RuleResult();

            if (!ran)
            {
                if (!data.Simulator.SimulatorVersion.SimulatorConfig.IsValid)
                {
                    result.BatonMessage = "FS INI Invalid";
                    result.Message = "FS INI file is invalid";
                    result.Status = FlightStatus.CAUTION;
                }

                ran = true;
            }

            return result;
        }
    }
}
