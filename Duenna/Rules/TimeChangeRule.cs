using EW.Duenna.Enums;
using EW.FlightSimulator.Common;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;
using System;

namespace EW.Duenna.Rules
{
    class TimeChangeRule : IRule
    {
        private DateTime lastDateTime;

        public RuleResult ProcessRule(FSData data, ILogger logger)
        {
            if (lastDateTime == default(DateTime))
                lastDateTime = data.Simulator.DateTimeZulu;

            var result = new RuleResult();

            var diff = (data.Simulator.DateTimeZulu - lastDateTime);

            if (Math.Abs(diff.TotalMinutes) >= 5)
            {
                result.Message = "Simulator Time Changed";
                result.Status = FlightStatus.INVALID;
                result.BatonMessage = $"Simulator Time Changed : [{lastDateTime.ToLongString()}] -> [{data.Simulator.DateTimeZulu.ToLongString()}]";
            }

            lastDateTime = data.Simulator.DateTimeZulu;
            return result;
        }
    }
}
