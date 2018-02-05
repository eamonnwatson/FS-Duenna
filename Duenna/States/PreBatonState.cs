using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.AirportFinder;
using EW.Duenna.Rules;
using EW.Duenna.Enums;

namespace EW.Duenna.States
{
    internal class PreBatonState : State
    {
        private IRule[] rules = new IRule[] 
        {
            new SlewRule(),
            new PausedRule(FlightStatus.INVALID),
            new CrashedRule(),
            new SimRateRule(),
            new OnGroundRule(),
            new ReadyRule(),
            new FSINIRule(),
        };

        public PreBatonState(Baton baton, DuennaConfiguration duennaConfiguration) : base(baton, duennaConfiguration)
        { }

        protected override State GetState(SimulatorData data)
        {
            foreach (var item in rules)
            {
                var result = item.ProcessRule(data);
                if (!string.IsNullOrWhiteSpace(result.Message))
                    mData.Messages.Add(result.Message);

                if (result.Status > mData.FlightStatus)
                    mData.FlightStatus = result.Status;

            }

            if (mData.GroundSpeed.TotalKnots > 5)
            {
                if (mData.FlightStatus == FlightStatus.VALID && configuration.AutoBaton)
                    return new BatonArmedState(baton, configuration);
                else
                {
                    mData.FlightStatus = FlightStatus.INVALID;
                    mData.Messages.Add("Aircraft > 5 knots");
                }
            }

            return this;
        }
    }
}
