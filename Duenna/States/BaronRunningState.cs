using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.Duenna.Enums;
using EW.Duenna.Rules;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Units;

namespace EW.Duenna.States
{
    internal class BatonRunningState : State
    {
        private Velocity maxGS;
        private Velocity maxIAS;
        private Altitude maxAlt;
        private Velocity maxMach;

        private IRule[] rules = new IRule[]
        {
            new CrashedRule(),
            new AircraftChangedRule(),
            new JumpedRule(),
            new RefuelledRule(),
            new SlewRule(),
            new PausedRule(FlightStatus.CAUTION),
            new SimRateRule(),
            new FSINIRule(),
        };


        public BatonRunningState(Baton baton, DuennaConfiguration duennaConfiguration) : base(baton, duennaConfiguration)
        { }

        protected override State GetState(SimulatorData data)
        {
            maxGS = FSMath.Max(data.Aircraft.GroundSpeed, maxGS);
            maxIAS = FSMath.Max(data.Aircraft.IndicatedAirspeed, maxIAS);
            maxAlt = FSMath.Max(data.Aircraft.TrueAltitude, maxAlt);
            maxMach = FSMath.Max(data.Aircraft.Mach, maxMach);

            mData.MaxAltitude = maxAlt;
            mData.MaxGroundSpeed = maxGS;
            mData.MaxIndicatedAirSpeed = maxIAS;
            mData.MaxMach = maxMach;
            









            throw new NotImplementedException();
        }
    }
}
