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
    class SimulatorDataBuilder : ISimulatorVersionHolder, IFSUIPCDataHolder, ISimulatorTimeHolder, ISimulatorDataHolder, ISimulatorDataBuilder
    {
        private SimulatorData simulator;

        private SimulatorDataBuilder() { simulator = new SimulatorData(); }

        public static ISimulatorVersionHolder Initialize()
        {
            return new SimulatorDataBuilder();
        }

        public IFSUIPCDataHolder AddSimulatorVersion(IFlightSim version)
        {
            simulator.SimulatorVersion = version;
            return this;
        }

        public ISimulatorTimeHolder AddFSUIPCData(Version fsuipcVersion, string fsuipcVersionString, Version dLLVersion, bool isConnectedToWideClient)
        {
            simulator.FSUIPCVersion = fsuipcVersion;
            simulator.FSUIPCVersionHumanReadable = fsuipcVersionString;
            simulator.FSUIPCClientDLLVersion = dLLVersion;
            simulator.IsConnectedToWideClient = isConnectedToWideClient;

            return this;
        }

        public ISimulatorDataHolder AddTimeData(DateTime dtZulu, DateTime dtLocal, TimeofDay tod, Season season)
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
