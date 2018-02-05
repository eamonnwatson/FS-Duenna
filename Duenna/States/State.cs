using EW.Duenna.Enums;
using EW.FlightSimulator.AirportFinder;
using EW.FlightSimulator.Common.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna.States
{
    internal abstract class State
    {
        protected Baton baton;
        protected DuennaConfiguration configuration;
        protected MonitorData mData;

        public State(Baton baton, DuennaConfiguration duennaConfiguration)
        {
            this.baton = baton;
            configuration = duennaConfiguration;
        }

        public void UpdateConfiguration(DuennaConfiguration config)
            => configuration = config;

        public Tuple<State, MonitorData> ProcessData(SimulatorData data)
        {
            var airport = Finder.FindClosestAirport(data.Aircraft.Position, data.Simulator.SimulatorVersion);

            mData = new MonitorData()
            {
                AircraftName = data.Aircraft.Name,
                AircraftEngineCount = data.Aircraft.EngineCount,
                AircraftEngineType = data.Aircraft.EngineType,
                ClosestAirport = airport,
                FlightSimDateTime = data.Simulator.DateTimeZulu,
                FlightSimulator = data.Simulator.SimulatorVersion.ShortName,
                FSUIPCConnected = data.Simulator.FSUIPCVersionHumanReadable,
                Position = data.Aircraft.Position,
                WatchDog = data.WatchDog,
                Altitude = data.Aircraft.TrueAltitude,
                GroundSpeed = data.Aircraft.GroundSpeed,
                FlightStatus = FlightStatus.VALID,
            };


            return Tuple.Create(GetState(data), mData);
        }

        protected abstract State GetState(SimulatorData data);
    }
}
