using EW.FlightSimulator.Common.Enums;
using EW.FlightSimulator.Common.Interfaces;
using System;

namespace EW.FlightSimulator.Common.Data
{
    public sealed class SimulatorData
    {
        public IFlightSim SimulatorVersion { get; internal set; }
        public Version FSUIPCVersion { get; internal set; }
        public Version FSUIPCClientDLLVersion { get; internal set; }
        public string FSUIPCVersionHumanReadable { get; internal set; }
        public bool IsConnectedToWideClient { get; internal set; }

        public DateTime DateTimeZulu { get; internal set; }
        public DateTime DateTimeLocal { get; internal set; }
        public Season Season { get; internal set; }
        public TimeofDay TOD { get; internal set; }
        public bool IsPaused { get; internal set; }
        public bool IsSlew { get; internal set; }
        public bool IsReady { get; internal set; }
        public bool IsCrashed { get; internal set; }
        public short SimulationRate { get; internal set; }
        public byte AirportNameDisplayCount { get; internal set; }

        internal SimulatorData() { }

        public override string ToString()
        {
            return SimulatorVersion.ToString();
        }

    }

}