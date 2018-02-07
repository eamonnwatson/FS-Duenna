using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;

namespace EW.Duenna.Rules
{
    class AircraftConfigRule : IRule
    {
        private DateTime lastUpdated;

        public RuleResult ProcessRule(SimulatorData data)
        {
            if (lastUpdated == default(DateTime))
                lastUpdated = data.Aircraft.AircraftConfig.ConfigFile.LastWriteTimeUtc;

            var result = new RuleResult();

            if (data.Aircraft.AircraftConfig.ConfigFile.LastWriteTimeUtc != lastUpdated)
            {
                lastUpdated = data.Aircraft.AircraftConfig.ConfigFile.LastWriteTimeUtc;
                result.Message = "Aircraft.CFG Updated";
                result.Status = FlightStatus.CAUTION;
            }

            return result;
        }
    }
}
