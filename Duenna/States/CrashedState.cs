using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.FlightSimulator.Common.Data;

namespace EW.Duenna.States
{
    internal class CrashedState : State
    {
        public CrashedState(Baton baton, DuennaConfiguration duennaConfiguration) : base(baton, duennaConfiguration)
        {
        }

        protected override State GetState(SimulatorData data)
        {
            mData.FlightStatus = Enums.FlightStatus.INVALID;
            mData.State = Enums.DuennaState.CRASHED;
            return this;
        }
    }
}
