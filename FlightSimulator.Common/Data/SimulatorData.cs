using EW.FlightSimulator.Common.Enums;
using EW.FlightSimulator.Common.Units;
using System;

namespace EW.FlightSimulator.Common.Data
{

    public class SimulatorData
    {
        public DateTime DataDateTime { get; internal set; }
        public Simulator Simulator { get; internal set; }
        public Aircraft Aircraft { get; internal set; }
        public Weather Weather { get; internal set; }
        public long WatchDog { get; internal set; }

        internal SimulatorData() { }

        public override string ToString()
            => $"{DataDateTime.ToString("yyyy-MM-dd hh:mm:ss")} : {Simulator} - {Aircraft} - {Weather} - {WatchDog.ToString()}";
    }

    public class Simulator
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

        internal Simulator() { }

        public override string ToString()
        {
            return SimulatorVersion.ToString();
        }

    }

    public class Aircraft
    {
        public IAircraftConfig AircraftConfig { get; internal set; }
        public string Name { get; internal set; }
        public string AirFileName { get; internal set; }
        public ushort AirFileChangedCount { get; internal set; }
        public bool OnGround { get; internal set; }
        public bool IsStall { get; internal set; }
        public bool IsOverspeed { get; internal set; }

        public GeoPosition Position { get; internal set; }

        public Altitude GroundAltitude { get; internal set; }
        public Altitude TrueAltitude { get; internal set; }
        public Altitude PressureAltitude { get; internal set; }

        public Velocity GroundSpeed { get; internal set; }
        public Velocity TrueAirspeed { get; internal set; }
        public Velocity IndicatedAirspeed { get; internal set; }
        public Velocity BarberPoleAirspeed { get; internal set; }
        public Velocity VerticalSpeed { get; internal set; }
        public Velocity Mach { get; internal set; }

        /// <summary>
        /// Airplane Heading in degrees True
        /// </summary>
        public double Heading { get; internal set; }
        public double MagneticVariation { get; internal set; }
        public double Bank { get; internal set; }
        public double Pitch { get; internal set; }

        public short EngineCount { get; internal set; }
        public EngineType EngineType { get; internal set; }

        public bool HasAutopilot { get; internal set; }
        public bool AutopilotMaster { get; internal set; }
        public Mass FuelWeight { get; internal set; }
        public Mass Weight { get; internal set; }

        internal Aircraft() { }

        public override string ToString()
        {
            return Name;
        }
    }

    public class Weather
    {
        public Velocity WindSpeed { get; internal set; }

        /// <summary>
        /// Current Wind Direction AT aircraft in degrees True
        /// </summary>
        public double WindDirection { get; internal set; }
        public double SurfaceTurbulence { get; internal set; }
        public Velocity SurfaceGusts { get; internal set; }
        public uint CloudCover { get; internal set; }
        public CloudOkta CloudCoverOkta { get; internal set; }
        public Altitude CloudBase { get; internal set; }
        public Temperature OAT { get; internal set; }
        public Temperature DewPoint { get; internal set; }
        public Pressure CurrentPressure { get; internal set; }
        public Distance Visibility { get; internal set; }

        internal Weather() { }

        public override string ToString()
        {
            return OAT.ToString();
        }
    }

}