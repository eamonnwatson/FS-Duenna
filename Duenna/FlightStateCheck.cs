using EW.FlightSimulator.Common.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna
{
    sealed class FlightStateCheck
    {
        private bool onGround = true;
        private bool stall = false;
        
        public Tuple<bool, string> CheckFlightStatus(FSData data)
        {
            if (onGround != data.Aircraft.OnGround)
                return Tuple.Create(true, GetFlyingStateChangedMessage(data));

            if (stall != data.Aircraft.IsStall)
                return Tuple.Create(true, GetStallingStateChangedMessage(data));

            return Tuple.Create(false, string.Empty);
        }

        private string GetStallingStateChangedMessage(FSData data)
        {
            string output = string.Empty;
            if (!stall && data.Aircraft.IsStall)
                output = "Aircraft entered stalled state ";
            else if (stall && !data.Aircraft.IsStall)
                output = "Aircraft exited stalled state ";

            stall = data.Aircraft.IsStall;
            return output + GetDataMessage(data);
        }

        private string GetFlyingStateChangedMessage(FSData data)
        {
            onGround = data.Aircraft.OnGround;
            return "Aircraft flying state changed " + GetDataMessage(data);
        }

        private string GetDataMessage(FSData data)
            => $"[ON GROUND: {data.Aircraft.OnGround}, STALL: {data.Aircraft.IsStall}, G-FORCE: {data.Aircraft.GForce.ToString("N2")}, VS: {data.Aircraft.VerticalSpeed.TotalFPM.ToString("N1")}]";
    }
}
