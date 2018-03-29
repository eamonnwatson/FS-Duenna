using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;
using System;

namespace EW.Duenna.Rules
{
    class TimeOutOfSyncRule : IRule
    {
        public RuleResult ProcessRule(FSData data, ILogger logger)
        {
            var result = new RuleResult();

            if (Math.Abs((data.Simulator.DateTimeZulu - DateTime.UtcNow).TotalMinutes) >= 3)
            {
                result.Message = "Sim Time out of sync";
                result.Status = FlightStatus.CAUTION;
            }

            return result;
        }
    }
}
