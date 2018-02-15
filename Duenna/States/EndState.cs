using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.FlightSimulator.Common.Data;

namespace EW.Duenna.States
{
    internal class EndState : State
    {
        public EndState(Baton baton, DuennaConfiguration duennaConfiguration) : base(baton, duennaConfiguration)
        {
        }

        protected override State GetState(FSData data)
        {
            mData.FlightStatus = baton.FlightStatus;
            mData.State = Enums.DuennaState.END;
            return this;
        }
    }
}
