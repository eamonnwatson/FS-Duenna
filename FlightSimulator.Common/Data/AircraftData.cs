using EW.FlightSimulator.Common.Enums;
using EW.FlightSimulator.Common.Interfaces;
using EW.FlightSimulator.Common.Units;

namespace EW.FlightSimulator.Common.Data
{
    public sealed class AircraftData
    {
        public IAircraftConfig AircraftConfig { get; internal set; }
        public string Name { get; internal set; }
        public string AirFileName { get; internal set; }
        public ushort AirFileChangedCount { get; internal set; }
        public bool OnGround { get; internal set; }
        public bool IsStall { get; internal set; }
        public bool IsOverspeed { get; internal set; }

        public bool BoostActive { get; internal set; }
        public double BoostDuration { get; internal set; }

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
        public double GForce { get; internal set; }

        public short EngineCount { get; internal set; }
        public EngineType EngineType { get; internal set; }

        public bool HasAutopilot { get; internal set; }
        public bool AutopilotMaster { get; internal set; }
        public bool AutoThrottleMaster { get; internal set; }
        public Mass FuelWeight { get; internal set; }
        public Mass Weight { get; internal set; }
        public Mass FuelFlow { get; internal set; }

        internal AircraftData() { }

        public override string ToString()
        {
            return Name;
        }
    }

}