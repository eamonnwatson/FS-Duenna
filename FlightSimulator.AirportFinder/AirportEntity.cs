using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.AirportFinder
{
    class AirportEntity
    {
        public string ICAO { get; set; }
        public string Name { get; set; }
        public string Country { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public int Altitude { get; set; }
        public bool InFS9 { get; set; }
        public bool InFSX { get; set; }
        public bool InP3DV1 { get; set; }
        public bool InP3DV2 { get; set; }
        public bool InP3DV3 { get; set; }
        public bool InP3DV4 { get; set; }
    }
}
