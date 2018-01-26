using EW.FlightSimulator.Common.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna.Map
{
    internal struct MapPoint
    {
        internal double Latitude { get; }
        internal double Longitude { get; }

        public MapPoint(double lat, double @long)
        {
            Latitude = lat;
            Longitude = @long;
        }
    }
}
