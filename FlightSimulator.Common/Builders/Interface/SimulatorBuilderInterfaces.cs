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
    interface IExpectSimulatorVersion
    {
        IExpectFSUIPCVersion AddSimulatorVersion(IFlightSim version);
    }

    interface IExpectFSUIPCVersion
    {
        IExpectSimulatorTimeData AddFSUIPCVersion(Version fsuipcVersion, string fsuipcVersionString, Version dLLVersion, bool isConnectedToWideClient);
    }

    interface IExpectSimulatorTimeData
    {
        IExpectSimulatorData AddTimeData(DateTime dtZulu, DateTime dtLocal, TimeofDay tod, Season season);
    }

    interface IExpectSimulatorData
    {
        ISimulatorDataBuilder AddSimulatorData(bool paused, bool slew, bool ready, bool crashed, short simrate, byte namedisplay);
    }

    interface ISimulatorDataBuilder
    {
        SimulatorData Build();
    }
}
