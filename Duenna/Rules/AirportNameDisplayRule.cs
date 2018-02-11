using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;

namespace EW.Duenna.Rules
{
    class AirportNameDisplayRule : IRule
    {
        private int nameDisplayCount = -1;

        public RuleResult ProcessRule(SimulatorData data)
        {
            var result = new RuleResult();

            if (nameDisplayCount == -1)
            {
                nameDisplayCount = data.Simulator.AirportNameDisplayCount;
                return result;
            }
            
            if (data.Simulator.AirportNameDisplayCount != nameDisplayCount)
            {
                result.Message = "Airport Name Display Changed";
                result.Status = FlightStatus.CAUTION;
                result.BatonMessage = $"Airport Name Display Changed : [{nameDisplayCount}] -> [{data.Simulator.AirportNameDisplayCount}]";
                nameDisplayCount = data.Simulator.AirportNameDisplayCount;
            }

            return result;
        }
    }
}
