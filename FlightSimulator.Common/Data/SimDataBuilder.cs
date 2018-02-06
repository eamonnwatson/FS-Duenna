using EW.FlightSimulator.Common.Enums;
using EW.FlightSimulator.Common.Units;
using System;

namespace EW.FlightSimulator.Common.Data
{
    internal class SimDataBuilder
    {
        SimulatorData simdata;
        Simulator simulator;
        Aircraft aircraft;
        Weather weather;

        internal SimDataBuilder(IFlightSim version, IAircraftConfig aircraftConfig)
        {
            simdata = new SimulatorData();
            simulator = new Simulator() { SimulatorVersion = version };
            aircraft = new Aircraft() { AircraftConfig = aircraftConfig };
            weather = new Weather();
        }

        internal SimulatorData Build(long ms)
        {
            simdata.Simulator = simulator;
            simdata.Aircraft = aircraft;
            simdata.Weather = weather;
            simdata.DataDateTime = DateTime.UtcNow;
            simdata.WatchDog = ms;
            return simdata;
        }

        internal SimDataBuilder AddFSUIPCData(Version fsuipcVersion, string fsuipcVersionString, Version dLLVersion, bool isConnectedToWideClient)
        {
            simulator.FSUIPCVersion = fsuipcVersion;
            simulator.FSUIPCVersionHumanReadable = fsuipcVersionString;
            simulator.FSUIPCClientDLLVersion = dLLVersion;
            simulator.IsConnectedToWideClient = isConnectedToWideClient;

            return this;
        }

        internal SimDataBuilder AddTimeData(DateTime dtZulu, DateTime dtLocal, TimeofDay tod, Season season)
        {
            simulator.DateTimeZulu = dtZulu;
            simulator.DateTimeLocal = dtLocal;
            simulator.TOD = tod;
            simulator.Season = season;

            return this;
        }

        internal SimDataBuilder AddSimulatorData(bool paused, bool slew, bool ready, bool crashed, short simrate, byte namedisplay)
        {
            simulator.IsPaused = paused;
            simulator.IsSlew = slew;
            simulator.IsReady = ready;
            simulator.IsCrashed = crashed;
            simulator.SimulationRate = simrate;
            simulator.AirportNameDisplayCount = namedisplay;

            return this;
        }

        internal SimDataBuilder AddAircraft(string name, string airfile, ushort airfilecount, bool onground, bool stall, bool overspeed)
        {
            aircraft.Name = name;
            aircraft.AirFileName = airfile;
            aircraft.AirFileChangedCount = airfilecount;
            aircraft.OnGround = onground;
            aircraft.IsStall = stall;
            aircraft.IsOverspeed = overspeed;

            return this;
        }

        internal SimDataBuilder AddPosition(Latitude latitude, Longitude longitude, Altitude groundAlt, Altitude trueAlt, Altitude pressureAlt)
        {
            aircraft.Position = new GeoPosition(latitude, longitude);
            aircraft.GroundAltitude = groundAlt;
            aircraft.PressureAltitude = pressureAlt;
            aircraft.TrueAltitude = trueAlt;

            return this;
        }

        internal SimDataBuilder AddSpeeds(Velocity gs, Velocity tas, Velocity ias, Velocity barber, Velocity vs, Velocity mach)
        {
            aircraft.GroundSpeed = gs;
            aircraft.TrueAirspeed = tas;
            aircraft.IndicatedAirspeed = ias;
            aircraft.BarberPoleAirspeed = barber;
            aircraft.VerticalSpeed = vs;
            aircraft.Mach = mach;
            return this;
        }

        internal SimDataBuilder AddOrientation(double hdg, double magvar, double pitch, double bank)
        {
            aircraft.Heading = hdg;
            aircraft.MagneticVariation = magvar;
            aircraft.Pitch = pitch;
            aircraft.Bank = bank;

            return this;
        }

        internal SimDataBuilder AddEngines(short engineCount, EngineType type)
        {
            aircraft.EngineCount = engineCount;
            aircraft.EngineType = type;
            return this;
        }

        internal SimDataBuilder AddWeights(Mass fuel, Mass total)
        {
            aircraft.Weight = total;
            aircraft.FuelWeight = fuel;
            return this;
        }

        internal SimDataBuilder AddAutopilot(bool hasAP, bool apMaster)
        {
            aircraft.HasAutopilot = hasAP;
            aircraft.AutopilotMaster = apMaster;
            return this;
        }

        internal SimDataBuilder AddWinds(Velocity windSpeed, double windDirection, double sfcTurb, Velocity sfcGusts)
        {
            weather.WindSpeed = windSpeed;
            weather.WindDirection = windDirection;
            weather.SurfaceTurbulence = sfcTurb;
            weather.SurfaceGusts = sfcGusts;
            return this;
        }

        internal SimDataBuilder AddClouds(uint cloudCover, CloudOkta okta, Altitude cloudbase, Distance visibility)
        {
            weather.CloudCover = cloudCover;
            weather.CloudCoverOkta = okta;
            weather.CloudBase = cloudbase;
            weather.Visibility = visibility;
            return this;
        }

        internal SimDataBuilder AddTemperature(Temperature oat, Temperature dewpoint)
        {
            weather.OAT = oat;
            weather.DewPoint = dewpoint;
            return this;
        }

        internal SimDataBuilder AddPressure(Pressure pressure)
        {
            weather.CurrentPressure = pressure;
            return this;
        }
    }
}
