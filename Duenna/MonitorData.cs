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
        public int AircraftEngineCount { get; internal set; }
        public EngineType AircraftEngineType { get; internal set; }
        public string AircraftName { get; internal set; }
        public Altitude Altitude { get; internal set; }
        public DateTime BatonGrabbed { get; internal set; }
        public TimeSpan BatonDuration { get; internal set; }
        public Distance BatonDistance { get; internal set; }
        public Airport ClosestAirport { get; internal set; }
        public DateTime FlightSimDateTime { get; internal set; }
        public string FlightSimulator { get; internal set; }
        public FlightStatus FlightStatus { get; internal set; }
        public string FSUIPCConnected { get; internal set; }
        public Velocity GroundSpeed { get; internal set; }
        public Velocity TrueAirSpeed { get; internal set; }
        public TimeSpan Inverted { get; internal set; }
        public string LastError { get; internal set; }
        public Altitude MaxAltitude { get; internal set; }
        public Velocity MaxGroundSpeed { get; internal set; }
        public Velocity MaxIndicatedAirSpeed { get; internal set; }
        public Velocity MaxMach { get; internal set; }
        public IList<string> Messages { get; } = new List<string>();
        public int NumBatonErrors { get; internal set; }
        public int NumOverspeed { get; internal set; }
        public int NumInverted { get; internal set; }
        public TimeSpan OverSpeed { get; internal set; }
        public TimeSpan Mach { get; internal set; }
        public GeoPosition Position { get; internal set; }
        public long WatchDog { get; internal set; }
        public DuennaState State { get; internal set; }
        public double WindDirection { get; internal set; }
        public Velocity WindSpeed { get; internal set; }

        internal MonitorData() { }
    }
}
