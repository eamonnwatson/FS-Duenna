using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;
using EW.FlightSimulator.Common.Units;

namespace EW.Duenna.Rules
{
    internal class RefuelledRule : IRule
    {
        private Mass lastfuelWeight;

        public RuleResult ProcessRule(FSData data, ILogger logger)
        {
            if (lastfuelWeight == null)
                lastfuelWeight = data.Aircraft.FuelWeight;

            var result = new RuleResult();

            if (data.Aircraft.FuelWeight.TotalKilograms > lastfuelWeight.TotalKilograms)
            {
                if (lastfuelWeight.TotalKilograms > 0 && 
                    lastfuelWeight.TotalKilograms < data.Aircraft.FuelWeight.TotalKilograms * 0.999 && 
                    !data.Aircraft.OnGround)
                {
                    result.Message = "Aircraft Refuelled";
                    result.Status = FlightStatus.INVALID;
                    result.BatonMessage = $"Aircraft has refuelled : [{lastfuelWeight.TotalKilograms:N2} kgs] -> [{data.Aircraft.FuelWeight.TotalKilograms:N2} kgs]";
                }

            }

            lastfuelWeight = data.Aircraft.FuelWeight;
            return result;
        }
    }
}
