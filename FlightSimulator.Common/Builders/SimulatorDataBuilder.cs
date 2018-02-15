using EW.FlightSimulator.Common.Builders.Interface;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Enums;
using EW.FlightSimulator.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Builders
{
    class SimulatorDataBuilder : IExpectSimulatorVersion, IExpectFSUIPCVersion, IExpectSimulatorTimeData, IExpectSimulatorData, ISimulatorDataBuilder
    {
        private SimulatorData simulator;

        private SimulatorDataBuilder() { simulator = new SimulatorData(); }

        public static IExpectSimulatorVersion Initialize()
        {
            return new SimulatorDataBuilder();
        }

        public IExpectFSUIPCVersion AddSimulatorVersion(IFlightSim version)
        {
            simulator.SimulatorVersion = version;
            return this;
        }

        public IExpectSimulatorTimeData AddFSUIPCVersion(Version fsuipcVersion, string fsuipcVersionString, Version dLLVersion, bool isConnectedToWideClient)
        {
            simulator.FSUIPCVersion = fsuipcVersion;
            simulator.FSUIPCVersionHumanReadable = fsuipcVersionString;
            simulator.FSUIPCClientDLLVersion = dLLVersion;
            simulator.IsConnectedToWideClient = isConnectedToWideClient;

            return this;
        }

        public IExpectSimulatorData AddTimeData(DateTime dtZulu, DateTime dtLocal, TimeofDay tod, Season season)
        {
            simulator.DateTimeZulu = dtZulu;
            simulator.DateTimeLocal = dtLocal;
            simulator.TOD = tod;
            simulator.Season = season;

            return this;
        }

        public ISimulatorDataBuilder AddSimulatorData(bool paused, bool slew, bool ready, bool crashed, short simrate, byte namedisplay)
        {
            simulator.IsPaused = paused;
            simulator.IsSlew = slew;
            simulator.IsReady = ready;
            simulator.IsCrashed = crashed;
            simulator.SimulationRate = simrate;
            simulator.AirportNameDisplayCount = namedisplay;

            return this;
        }

        public SimulatorData Build()
        {
            return simulator;
        }
    }
}
