using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;
using System;

namespace EW.Duenna.Rules
{
    class AircraftConfigValidRule : IRule
    {
        public RuleResult ProcessRule(FSData data, ILogger logger)
        {

            var result = new RuleResult();

            if (!data.Aircraft.AircraftConfig.IsValid || data.Aircraft.AircraftConfig.IsError)
            {
                result.Message = "Aircraft.CFG Invalid" + Environment.NewLine + data.Aircraft.AircraftConfig.Message;
                result.Status = FlightStatus.INVALID;
            }

            return result;
        }
    }
}
