using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.FlightSimulator.Common.Data;

namespace EW.Duenna.States
{
    internal class CrashedState : State
    {
        public CrashedState(StateConstructorData data) : base(data)
        {
            logger.Log("Starting Crashed State", true);
        }

        protected override State GetState(FSData data)
        {
            outputMonitorData.FlightStatus = Enums.FlightStatus.INVALID;
            outputMonitorData.State = Enums.DuennaState.CRASHED;
            return this;
        }
    }
}
