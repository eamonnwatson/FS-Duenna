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

        public RuleResult ProcessRule(FSData data)
        {
            data.Aircraft.AircraftConfig.Parse();

            if (lastUpdated == default(DateTime))
                lastUpdated = data.Aircraft.AircraftConfig.ConfigFile.LastWriteTimeUtc;

            var result = new RuleResult();

            if (data.Aircraft.AircraftConfig.ConfigFile.LastWriteTimeUtc != lastUpdated)
            {
                result.Message = "Aircraft.CFG Updated";
                result.BatonMessage = "Aircraft.CFG File was updated at " + data.Aircraft.AircraftConfig.ConfigFile.LastWriteTimeUtc.ToLongString();
                result.Status = FlightStatus.CAUTION;
                lastUpdated = data.Aircraft.AircraftConfig.ConfigFile.LastWriteTimeUtc;
            }

            return result;
        }
    }
}
