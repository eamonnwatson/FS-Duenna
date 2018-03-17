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
    internal class SimRateRule : IRule
    {
        private bool simRateChanged;
        
        public RuleResult ProcessRule(FSData data, ILogger logger)
        {
            var result = new RuleResult();

            if (data.Simulator.SimulationRate > 1 && !simRateChanged)
            {
                simRateChanged = true;
                result.BatonMessage = $"Simulator Rate was changed to {data.Simulator.SimulationRate}";
            }
            else if (data.Simulator.SimulationRate == 1 && simRateChanged)
                simRateChanged = false;


            if (data.Simulator.SimulationRate > 1)
            {
                result.Message = $"Simulator Rate Changed to {data.Simulator.SimulationRate}";
                result.Status = FlightStatus.INVALID;
            }

            return result;
        }
    }
}
