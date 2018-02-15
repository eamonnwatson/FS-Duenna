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
    sealed class PreBatonState : State
    {
        private IRule[] rules = new IRule[] 
        {
            new CrashedRule(),
            new FSINIRule(),
            new OnGroundRule(),
            new PausedRule(),
            new ReadyRule(),
            new SimRateRule(),
            new SlewRule(),
        };

        public PreBatonState(Baton baton, DuennaConfiguration duennaConfiguration) : base(baton, duennaConfiguration)
        { }

        protected override State GetState(FSData data)
        {
            foreach (var item in rules)
            {
                var result = item.ProcessRule(data);
                if (!string.IsNullOrWhiteSpace(result.Message))
                    mData.Messages.Add(result.Message);

                if (result.Status > mData.FlightStatus)
                    mData.FlightStatus = result.Status;

            }

            mData.State = DuennaState.PRE_BATON;

            if (mData.FlightStatus != FlightStatus.VALID)
                return this;

            if (mData.GroundSpeed.TotalKnots > 5)
            {
                if (configuration.AutoBaton)
                    return new BatonArmedState(baton, configuration);
                else
                {
                    mData.FlightStatus = FlightStatus.INVALID;
                    mData.Messages.Add("Aircraft > 5 knots");
                }
            }
            else if (mData.GroundSpeed.TotalKnots == 0)
            {
                if (configuration.StartBaton)
                {
                    configuration.StartBaton = false;
                    StartBaton(data);
                    return new BatonRunningState(baton, configuration);
                }
            }

            return this;
        }
    }
}
