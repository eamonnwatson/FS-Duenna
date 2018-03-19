using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Builders.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.FlightSimulator.Common.Interfaces;
using EW.FlightSimulator.Common.Units;
using EW.FlightSimulator.Common.Enums;

namespace EW.FlightSimulator.Common.Builders
{
    class AircraftDataBuilder : IExpectAircraftConfig, IExpectAircraftData, IExpectAircraftPosition, IExpectAircraftSpeeds, IExpectAircraftOrientation, IExpectAircraftEngines, IExpectAircraftWeights, 
        IExpectAircraftAutopilot, IAircraftDataBuilder
    {
        private AircraftData aircraft;

        private AircraftDataBuilder() { aircraft = new AircraftData(); }

        public static IExpectAircraftConfig Initialize()
        {
            return new AircraftDataBuilder();
        }

        public IExpectAircraftPosition AddAircraft(string name, string airfile, ushort airfilecount, bool onground, bool stall, bool overspeed)
        {
            aircraft.Name = name;
            aircraft.AirFileName = airfile;
            aircraft.AirFileChangedCount = airfilecount;
            aircraft.OnGround = onground;
            aircraft.IsStall = stall;
            aircraft.IsOverspeed = overspeed;

            return this;
        }

        public IAircraftDataBuilder AddAutopilot(bool hasAP, bool apMaster, bool atMaster)
        {
            aircraft.HasAutopilot = hasAP;
            aircraft.AutopilotMaster = apMaster;
            aircraft.AutoThrottleMaster = atMaster;
            return this;
        }

        public IExpectAircraftData AddConfig(IAircraftConfig aircraftConfig)
        {
            aircraft.AircraftConfig = aircraftConfig;
            return this;
        }

        public IExpectAircraftWeights AddEngines(short engineCount, EngineType type, bool boostActive, double boostDuration)
        {
            aircraft.EngineCount = engineCount;
            aircraft.EngineType = type;
            aircraft.BoostActive = boostActive;
            aircraft.BoostDuration = boostDuration;
            return this;
        }

        public IExpectAircraftEngines AddOrientation(double hdg, double magvar, double pitch, double bank, double gforce)
        {
            aircraft.Heading = hdg;
            aircraft.MagneticVariation = magvar;
            aircraft.Pitch = pitch;
            aircraft.Bank = bank;
            aircraft.GForce = gforce;

            return this;
        }

        public IExpectAircraftSpeeds AddPosition(Latitude latitude, Longitude longitude, Altitude groundAlt, Altitude trueAlt, Altitude pressureAlt)
        {
            aircraft.Position = new GeoPosition(latitude, longitude);
            aircraft.GroundAltitude = groundAlt;
            aircraft.PressureAltitude = pressureAlt;
            aircraft.TrueAltitude = trueAlt;

            return this;
        }

        public IExpectAircraftOrientation AddSpeeds(Velocity gs, Velocity tas, Velocity ias, Velocity barber, Velocity vs, Velocity mach)
        {
            aircraft.GroundSpeed = gs;
            aircraft.TrueAirspeed = tas;
            aircraft.IndicatedAirspeed = ias;
            aircraft.BarberPoleAirspeed = barber;
            aircraft.VerticalSpeed = vs;
            aircraft.Mach = mach;
            return this;
        }

        public IExpectAircraftAutopilot AddWeights(Mass fuel, Mass total, Mass fuelflow)
        {
            aircraft.Weight = total;
            aircraft.FuelWeight = fuel;
            aircraft.FuelFlow = fuelflow;
            return this;
        }

        public AircraftData Build()
        {
            return aircraft;
        }
    }
}
