using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Enums;
using EW.FlightSimulator.Common.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna
{
    public class MonitorData
    {
        public DuennaMode Mode { get; set; }
        public FlightStatus FlightStatus { get; set; }
        public Aircraft Aircraft { get; set; }
        public Airport ClosestAirport { get; set; }
        public BatonInfo BatonInfo { get; set; }
        public Simulator Simulator { get; set; }
    }

    public class BatonInfo
    {
        public DateTime Grabbed { get; set; }
        public Distance DistanceTravelled { get; set; }
        public int Errors { get; set; }
        public string LastError { get; set; }
        public Velocity MaxGS { get; set; }
        public Velocity MaxIAS { get; set; }
        public Altitude MaxAlt { get; set; }
        public Velocity MaxMach { get; set; }
    }
}
