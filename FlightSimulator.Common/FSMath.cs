using EW.FlightSimulator.Common.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common
{
    public static class FSMath
    {
        public static Altitude Max(Altitude a1, Altitude a2)
            => a1.TotalMetres > a2.TotalMetres ? a1 : a2;

        public static Velocity Max(Velocity v1, Velocity v2)
            => v1.TotalKnots > v2.TotalKnots ? v1 : v2;

        public static double CalculateHeading(double headingOne, double headingTwo)
        {
            double a = headingTwo - headingOne;
            double b = Math.Abs(a);

            if (b <= 180)
                return b == 180 ? b : a;
            else if (headingTwo > headingOne)
                return b - 360;
            else
                return 360 - b;
        }

    }
}
