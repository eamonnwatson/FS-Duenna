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
        private DateTime lastUpdated;

        public RuleResult ProcessRule(FSData data)
        {
            data.Simulator.SimulatorVersion.SimulatorConfig.Parse();

            if (lastUpdated == default(DateTime))
                lastUpdated = data.Simulator.SimulatorVersion.SimulatorConfig.ConfigFile.LastWriteTimeUtc;
            
            var result = new RuleResult();

            if (data.Simulator.SimulatorVersion.SimulatorConfig.ConfigFile.LastWriteTimeUtc != lastUpdated)
            {
                result.Message = "FS INI File Updated";
                result.BatonMessage = "INI File was updated at " + data.Aircraft.AircraftConfig.ConfigFile.LastWriteTimeUtc.ToLongString();
                result.Status = FlightStatus.CAUTION;
                lastUpdated = data.Aircraft.AircraftConfig.ConfigFile.LastWriteTimeUtc;
            }

            if (!data.Simulator.SimulatorVersion.SimulatorConfig.IsValid)
            {
                result.Message = "FS INI Invalid" + Environment.NewLine + data.Simulator.SimulatorVersion.SimulatorConfig.Message;
                result.Status = FlightStatus.INVALID;
            }

            return result;
        }
    }
}
