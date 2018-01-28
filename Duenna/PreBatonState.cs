using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.AirportFinder;

namespace EW.Duenna
{
    class PreBatonState : IState
    {
        private Baton baton;
        private DuennaConfiguration configuration;

        public PreBatonState(Baton baton, DuennaConfiguration duennaConfiguration)
        {
            this.baton = baton;
            configuration = duennaConfiguration;
        }

        public void UpdateConfiguration(DuennaConfiguration config)
        {
            configuration = config;
        }

        public Tuple<IState, MonitorData> ProcessData(SimulatorData data)
        {
            var airport = Finder.FindClosestAirport(data.Aircraft.Position, data.Simulator.SimulatorVersion);

            var mData = new MonitorData()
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
                GroundSpeed = data.Aircraft.GroundSpeed
            };

            //Check Slew
            //Check Paused
            //Check Crashed
            //Check SimRate
            //Check onGround
            //Check Ready
            //Check FS INI File

            // if gs > 5 knots and autobaton change state to rolling baton armed




            return Tuple.Create<IState, MonitorData>(this, mData);
        }
    }
}
