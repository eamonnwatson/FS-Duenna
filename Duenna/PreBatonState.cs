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
        public Tuple<IState, MonitorData> UpdateState(SimulatorData data, Baton baton)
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





            return Tuple.Create<IState, MonitorData>(this, mData);
        }
    }
}
