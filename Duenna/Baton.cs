using EW.FlightSimulator.AirportFinder;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna
{
    class Baton
    {
        private Sim flightSimulator;
        private Aircraft aircraft;
        private Location startLocation;
        private Location endLocation;


        public void StartBaton(SimulatorData data)
        {
            var airport = Finder.FindClosestAirport(data.Aircraft.Position, data.Simulator.SimulatorVersion, true);

            flightSimulator = new Sim()
            {
                FSUIPCVersion = data.Simulator.FSUIPCVersionHumanReadable,
                FSUIPCClientVersion = data.Simulator.FSUIPCClientDLLVersion,
                AirportFinderVersion = Finder.DLLVersion,
                AirportDatabaseVersion = Finder.AirportDBVersion,
                FlightSimulator = data.Simulator.SimulatorVersion,
                FSEXEVersion = data.Simulator.SimulatorVersion.FSEXEVersion,
                FSLocation = data.Simulator.SimulatorVersion.FlightSimulatorPath,
                CFGLocation = data.Simulator.SimulatorVersion.SimulatorConfig.ConfigFile.FullName,
                CFGLastUpdated = data.Simulator.SimulatorVersion.SimulatorConfig.ConfigFile.LastWriteTimeUtc,
                CFGFileSize = data.Simulator.SimulatorVersion.SimulatorConfig.ConfigFile.Length,
                CFGMessage = data.Simulator.SimulatorVersion.SimulatorConfig.Message
            };

            aircraft = data.Aircraft;

            startLocation = new Location()
            {
                InternetDateTime = InternetDateTime.GetNTPTime(),
                SystemDateTime = DateTime.UtcNow,
                FSLocalTime = data.Simulator.DateTimeLocal,
                FSUTCTime = data.Simulator.DateTimeZulu,
                GrossWeight = data.Aircraft.Weight,
                FuelWeight = data.Aircraft.FuelWeight,
                Airport = airport,
                Weather = data.Weather
            };
        }


    }

    internal class Location
    {
        public InternetDateTime InternetDateTime { get; set; }
        public DateTime SystemDateTime { get; set; }
        public DateTime FSLocalTime { get; set; }
        public DateTime FSUTCTime { get; set; }
        public Mass GrossWeight { get; set; }
        public Mass FuelWeight { get; set; }
        public Airport Airport { get; set; }
        public Weather Weather { get; set; }
    }

    internal class Sim
    {
        public string FSUIPCVersion { get; set; }
        public Version FSUIPCClientVersion { get; set; }
        public Version AirportFinderVersion { get; set; }
        public Version AirportDatabaseVersion { get; set; }
        public IFlightSim FlightSimulator { get; set; }
        public string FSEXEVersion { get; set; }
        public string FSLocation { get; set; }
        public string CFGLocation { get; set; }
        public DateTime CFGLastUpdated { get; set; }
        public long CFGFileSize { get; set; }
        public string CFGMessage { get; set; }
        
    }
}
