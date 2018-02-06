using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;

namespace EW.Duenna.Rules
{
    internal class FSINIRule : IRule
    {
        public RuleResult ProcessRule(SimulatorData data)
        {
            var result = new RuleResult();

            data.Simulator.SimulatorVersion.SimulatorConfig.Parse();

            if (!data.Simulator.SimulatorVersion.SimulatorConfig.IsValid)
            {
                result.Message = "FS INI Invalid" + Environment.NewLine + data.Simulator.SimulatorVersion.SimulatorConfig.Message;
                result.Status = FlightStatus.INVALID;
            }

            return result;
        }
    }
}
