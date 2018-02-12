using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.Duenna.Enums;
using EW.Duenna.Rules;
using EW.FlightSimulator.AirportFinder;
using EW.FlightSimulator.Common.Data;

namespace EW.Duenna.States
{
    internal class BatonArmedState : State
    {
        private IRule[] rules = new IRule[]
        {
            new SlewRule(),
            new PausedRule(),
            new CrashedRule(),
            new SimRateRule(),
            new OnGroundRule(),
            new ReadyRule(),
            new FSINIRule(),
        };

        public BatonArmedState(Baton baton, DuennaConfiguration duennaConfiguration) : base(baton, duennaConfiguration)
        { }

        protected override State GetState(SimulatorData data)
        {
            // Default to caution status in baton armed state
            mData.FlightStatus = FlightStatus.CAUTION;

            foreach (var item in rules)
            {
                var result = item.ProcessRule(data);
                if (!string.IsNullOrWhiteSpace(result.Message))
                    mData.Messages.Add(result.Message);

                if (result.Status > mData.FlightStatus)
                    mData.FlightStatus = result.Status;

            }

            mData.State = DuennaState.BATON_ARMED;

            if (data.Aircraft.GroundSpeed.TotalKnots > 50 && mData.FlightStatus == FlightStatus.CAUTION)
            {
                var airport = Finder.FindClosestAirport(data.Aircraft.Position, data.Simulator.SimulatorVersion, true);

                baton.StartBaton(data, airport);
                return new BatonRunningState(baton, configuration);
            }
                

            if (data.Aircraft.GroundSpeed.TotalKnots < 5 || mData.FlightStatus == FlightStatus.INVALID)
                return new PreBatonState(baton, configuration);

            return this;
        }
    }
}
