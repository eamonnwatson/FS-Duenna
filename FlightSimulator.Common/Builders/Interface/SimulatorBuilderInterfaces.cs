using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Enums;
using EW.FlightSimulator.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Builders.Interface
{
    interface ISimulatorVersionHolder
    {
        IFSUIPCDataHolder AddSimulatorVersion(IFlightSim version);
    }

    interface IFSUIPCDataHolder
    {
        ISimulatorTimeHolder AddFSUIPCData(Version fsuipcVersion, string fsuipcVersionString, Version dLLVersion, bool isConnectedToWideClient);
    }

    interface ISimulatorTimeHolder
    {
        ISimulatorDataHolder AddTimeData(DateTime dtZulu, DateTime dtLocal, TimeofDay tod, Season season);
    }

    interface ISimulatorDataHolder
    {
        ISimulatorDataBuilder AddSimulatorData(bool paused, bool slew, bool ready, bool crashed, short simrate, byte namedisplay);
    }

    interface ISimulatorDataBuilder
    {
        SimulatorData Build();
    }
}
