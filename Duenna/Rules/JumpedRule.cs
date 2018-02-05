using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Units;

namespace EW.Duenna.Rules
{
    class JumpedRule : IRule
    {
        private DateTime lastPositionDT;
        private GeoPosition lastPosition;
        private Altitude lastAltitude;

        public RuleResult ProcessRule(SimulatorData data)
        {
            if (lastPositionDT == default(DateTime))
                lastPositionDT = data.Simulator.DateTimeZulu;

            if (lastPosition == null)
                lastPosition = data.Aircraft.Position;

            if (lastAltitude == null)
                lastAltitude = data.Aircraft.TrueAltitude;

            var result = new RuleResult();
            
            var interval = data.Simulator.DateTimeZulu - lastPositionDT;
            var seconds = interval.TotalSeconds;

            if (data.Aircraft.Position.DistanceTo(lastPosition).TotalMetres > 500)
            {
                if (seconds < 1)
                    seconds = 1;

                if (data.Aircraft.Position.DistanceTo(lastPosition).TotalNauticalMiles > 2 * (seconds / (60 *60)) * data.Aircraft.GroundSpeed.TotalKnots)
                {
                    result.Message = "Aircraft has jumped";
                    result.Status = FlightStatus.INVALID;
                    return result;
                }
            }                

            if (Math.Abs(data.Aircraft.TrueAltitude.TotalFeet - lastAltitude.TotalFeet) > 200)
            {
                var vs = data.Aircraft.VerticalSpeed.TotalFPM;

                if (Math.Abs(vs) < 1000)
                    vs = Math.Sign(data.Aircraft.TrueAltitude.TotalFeet - lastAltitude.TotalFeet) * 1000;

                if ((data.Aircraft.TrueAltitude.TotalFeet - lastAltitude.TotalFeet) > 2 * (seconds / 60) * vs)
                {
                    if (Math.Sign(data.Aircraft.TrueAltitude.TotalFeet - lastAltitude.TotalFeet) == Math.Sign(vs) || data.Aircraft.TrueAltitude.TotalFeet - lastAltitude.TotalFeet > data.Aircraft.TrueAltitude.TotalFeet * 0.1)
                    {
                        result.Message = "Aircraft has jumped";
                        result.Status = FlightStatus.INVALID;
                        return result;
                    }
                }
            }


            return result;
        }
    }
}
