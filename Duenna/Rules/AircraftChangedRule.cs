using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;

namespace EW.Duenna.Rules
{
    internal class AircraftChangedRule : IRule
    {
        private int aircraftCount;
        private string aircraftName;

        public RuleResult ProcessRule(FSData data, ILogger logger)
        {
            if (aircraftCount == 0)
                aircraftCount = data.Aircraft.AirFileChangedCount;

            if (string.IsNullOrWhiteSpace(aircraftName))
                aircraftName = data.Aircraft.Name;

            var result = new RuleResult();

            if (aircraftName != data.Aircraft.Name)
            {
                result.Message = "Aircraft has changed";
                result.Status = FlightStatus.INVALID;
                result.BatonMessage = $"Aircraft Changed : [{aircraftName}] -> [{data.Aircraft.Name}]";
                aircraftName = data.Aircraft.Name;
            }

            return result;
        }
    }
}
