using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Enums;
using EW.FlightSimulator.Common.Units;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna
{
    public class MonitorData
    {
        public int AircraftEngineCount { get; set; }
        public EngineType AircraftEngineType { get; set; }
        public string AircraftName { get; set; }
        public Altitude Altitude { get; set; }
        public DateTime BatonGrabbed { get; set; }
        public TimeSpan BatonDuration { get; set; }
        public Distance BatonDistance { get; set; }
        public Airport ClosestAirport { get; set; }
        public DateTime FlightSimDateTime { get; set; }
        public string FlightSimulator { get; set; }
        public FlightStatus FlightStatus { get; set; }
        public string FSUIPCConnected { get; set; }
        public Velocity GroundSpeed { get; set; }
        public Velocity TrueAirSpeed { get; set; }
        public TimeSpan Inverted { get; set; }
        public string LastError { get; set; }
        public Altitude MaxAltitude { get; set; }
        public Velocity MaxGroundSpeed { get; set; }
        public Velocity MaxIndicatedAirSpeed { get; set; }
        public Velocity MaxMach { get; set; }
        public IList<string> Messages { get; } = new List<string>();
        public int NumBatonErrors { get; set; }
        public int NumOverspeed { get; set; }
        public int NumInverted { get; set; }
        public TimeSpan OverSpeed { get; set; }
        public TimeSpan Mach { get; set; }
        public GeoPosition Position { get; set; }
        public long WatchDog { get; set; }
        public DuennaState State { get; set; }
        public double WindDirection { get; set; }
        public Velocity WindSpeed { get; set; }
    }
}
