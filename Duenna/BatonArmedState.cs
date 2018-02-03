using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;

namespace EW.Duenna
{
    class BatonArmedState : State
    {
        public BatonArmedState(Baton baton, DuennaConfiguration duennaConfiguration) : base(baton, duennaConfiguration)
        {
        }

        protected override State GetState(SimulatorData data)
        {
            // Default to caution status in baton armed state
            mData.FlightStatus = FlightStatus.CAUTION;

            return this;
        }
    }
}
