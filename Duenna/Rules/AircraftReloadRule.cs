using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna.Rules
{
    class AircraftReloadRule : IRule
    {
        private int aircraftCount;

        public RuleResult ProcessRule(FSData data, ILogger logger)
        {
            if (aircraftCount == 0)
                aircraftCount = data.Aircraft.AirFileChangedCount;

            var result = new RuleResult();

            if (aircraftCount != data.Aircraft.AirFileChangedCount)
            {
                result.Message = "Aircraft Changed or Reloaded";
                result.Status = FlightStatus.CAUTION;
                result.BatonMessage = $"Aircraft has changed or been reloaded : [{aircraftCount}] -> [{data.Aircraft.AirFileChangedCount}]";
                aircraftCount = data.Aircraft.AirFileChangedCount;
            }
            
            return result;
        }
    }
}
