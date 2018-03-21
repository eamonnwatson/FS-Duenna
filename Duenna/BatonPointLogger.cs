using EW.FlightSimulator.Common;
using EW.FlightSimulator.Common.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna
{
    sealed class BatonPointLogger
    {
        private FlightPoint lastPoint;
        
        public bool LogPoint(FSData data, FlightPoint point)
        {
            if (lastPoint == null)
            {
                lastPoint = point;
                return true;
            }

            // Log points
            // Every 2 second on ground
            // Every 5 seconds below 1000 ft AGL
            // Every 30 seconds above 1000ft AGL when altitude changes by 100 feet
            // Every 30 seconds above 1000ft AGL when heading changes by 2 degrees
            // Every 5 minutes when on constant heading and altitude normally

            var logPoint = false;

            var seconds = (DateTime.UtcNow - lastPoint.PointDateTime).TotalSeconds;
            var altitude = (data.Aircraft.TrueAltitude - data.Aircraft.GroundAltitude).TotalFeet;
            var altitudeChange = Math.Abs((data.Aircraft.TrueAltitude - lastPoint.Altitude).TotalFeet);
            var headingChange = Math.Abs(FSMath.CalculateHeading(lastPoint.Heading, data.Aircraft.Heading));

            if (data.Aircraft.OnGround && seconds >= 2)
                logPoint = true;
            else if (!data.Aircraft.OnGround && altitude <= 1000 && seconds >= 5)
                logPoint = true;
            else if (!data.Aircraft.OnGround && altitude > 1000 && seconds >= 30 && altitudeChange > 100)
                logPoint = true;
            else if (!data.Aircraft.OnGround && altitude > 1000 && seconds >= 30 && headingChange >= 2)
                logPoint = true;
            else if (!data.Aircraft.OnGround && altitude > 1000 && seconds >= 300)
                logPoint = true;

            if (logPoint)
                lastPoint = point;
            
            return logPoint;
        }


    }
}
