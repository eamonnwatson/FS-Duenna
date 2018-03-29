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
                result.Status = FlightStatus.INVALID;
            }

            return result;
        }
    }
}
