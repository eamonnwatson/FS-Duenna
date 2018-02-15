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
    interface IAircraftConfigHolder
    {
        IAircraftDataHolder AddConfig(IAircraftConfig aircraftConfig);
    }

    interface IAircraftDataHolder
    {
        IAircraftPositionHolder AddAircraft(string name, string airfile, ushort airfilecount, bool onground, bool stall, bool overspeed);
    }

    interface IAircraftPositionHolder
    {
        IAircraftSpeedsHolder AddPosition(Latitude latitude, Longitude longitude, Altitude groundAlt, Altitude trueAlt, Altitude pressureAlt);
    }

    interface IAircraftSpeedsHolder
    {
        IAircraftOrientationHolder AddSpeeds(Velocity gs, Velocity tas, Velocity ias, Velocity barber, Velocity vs, Velocity mach);
    }

    interface IAircraftOrientationHolder
    {
        IAircraftEngineHolder AddOrientation(double hdg, double magvar, double pitch, double bank);
    }

    interface IAircraftEngineHolder
    {
        IAircraftWeightsHolder AddEngines(short engineCount, EngineType type);
    }

    interface IAircraftWeightsHolder
    {
        IAircraftAutopilotHolder AddWeights(Mass fuel, Mass total);
    }

    interface IAircraftAutopilotHolder
    {
        IAircraftDataBuilder AddAutopilot(bool hasAP, bool apMaster);
    }

    interface IAircraftDataBuilder
    {
        AircraftData Build();
    }

}
