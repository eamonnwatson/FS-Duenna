using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Units
{
    public static class FSMath
    {
        public static Altitude Max(Altitude a1, Altitude a2)
            => a1.TotalMetres > a2.TotalMetres ? a1 : a2;

        public static Velocity Max(Velocity v1, Velocity v2)
            => v1.TotalKnots > v2.TotalKnots ? v1 : v2;

    }
}
