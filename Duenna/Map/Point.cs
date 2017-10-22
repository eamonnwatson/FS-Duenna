using EW.FlightSimulator.Common.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna.Map
{
    internal struct Point
    {
        internal Latitude Latitude { get; }
        internal Longitude Longitude { get; }

        public Point(Latitude lat, Longitude @long)
        {
            Latitude = lat;
            Longitude = @long;
        }
    }
}
