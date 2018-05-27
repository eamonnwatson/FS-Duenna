using EW.FlightSimulator.Common.Units;
using System.Collections.Generic;

namespace EW.Duenna.Map
{
    public class MapOptions
    {
        public GeoPosition StartingPoint { get; set; }
        public GeoPosition EndingPoint { get; set; }
        public IList<GeoPosition> Path { get; set; }

        public MapOptions()
        {
            Path = new List<GeoPosition>();
        }
    }
}