using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Enums;
using EW.FlightSimulator.Common.Interfaces;
using EW.FlightSimulator.Common.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Builders.Interface
{
    interface IExpectAircraftConfig
    {
        IExpectAircraftData AddConfig(IAircraftConfig aircraftConfig);
    }

    interface IExpectAircraftData
    {
        IExpectAircraftPosition AddAircraft(string name, string airfile, ushort airfilecount, bool onground, bool stall, bool overspeed);
    }

    interface IExpectAircraftPosition
    {
        IExpectAircraftSpeeds AddPosition(Latitude latitude, Longitude longitude, Altitude groundAlt, Altitude trueAlt, Altitude pressureAlt);
    }

    interface IExpectAircraftSpeeds
    {
        IExpectAircraftOrientation AddSpeeds(Velocity gs, Velocity tas, Velocity ias, Velocity barber, Velocity vs, Velocity mach);
    }

    interface IExpectAircraftOrientation
    {
        IExpectAircraftEngines AddOrientation(double hdg, double magvar, double pitch, double bank, double gforce);
    }

    interface IExpectAircraftEngines
    {
        IExpectAircraftWeights AddEngines(short engineCount, EngineType type, bool boostActive, double boostDuration);
    }

    interface IExpectAircraftWeights
    {
        IExpectAircraftAutopilot AddWeights(Mass fuel, Mass total, Mass fuelflow);
    }

    interface IExpectAircraftAutopilot
    {
        IAircraftDataBuilder AddAutopilot(bool hasAP, bool apMaster, bool atMaster);
    }

    interface IAircraftDataBuilder
    {
        AircraftData Build();
    }

}
