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
