using EW.Duenna.Enums;
using EW.FlightSimulator.AirportFinder;
using EW.FlightSimulator.Common;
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
        public bool IsStarted { get; private set; } = false;

        private string startingAircraftConfig;
        private string startingSimConfig;

        public Sim FlightSimulator { get; private set; }
        public Aircraft Aircraft { get; private set; }
        public Location StartLocation { get; private set; }
        public Location EndLocation { get; private set; }
        public EnrouteData EnrouteData { get; private set; }
        private IList<FlightPoint> points;
        private IList<FlightError> errors;

        public Baton()
        {
            points = new List<FlightPoint>();
            errors = new List<FlightError>();
        }

        public void StartBaton(SimulatorData data, Airport airport)
        {
            startingAircraftConfig = data.Aircraft.AircraftConfig.ConfigFileContents;
            startingSimConfig = data.Simulator.SimulatorVersion.SimulatorConfig.ConfigFileContents;

            FlightSimulator = new Sim()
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

            Aircraft = data.Aircraft;

            StartLocation = new Location()
            {
                InternetDateTime = InternetDateTime.GetNTPTime(),
                SystemDateTime = DateTime.UtcNow,
                FSLocalTime = data.Simulator.DateTimeLocal,
                FSUTCTime = data.Simulator.DateTimeZulu,
                GrossWeight = data.Aircraft.Weight,
                FuelWeight = data.Aircraft.FuelWeight,
                Airport = airport,
                Weather = data.Weather,
                Position = data.Aircraft.Position,
            };

            LogPoint(data);

            IsStarted = true;
        }

        public void LogPoint(SimulatorData data)
        {

            var point = GetFlightPoint(data);
            // Log points
            // Every 1 second on ground
            // Every 5 seconds below 1000 ft AGL
            // Above 1000ft AGL when altitude changes by 1000 feet and 30 seconds
            // Above 1000ft AGL when heading changes by 2 degrees and 30 seconds
            // Every 5 minutes when on constant heading normally.

            var logPoint = false;

            if (points.Count == 0)
                logPoint = true;
            else
            {
                var lastPoint = points.Last();
                var seconds = (DateTime.UtcNow - lastPoint.PointDateTime).TotalSeconds;
                var altitude = (data.Aircraft.TrueAltitude - data.Aircraft.GroundAltitude).TotalFeet;

                if (data.Aircraft.OnGround && seconds >= 1)
                    logPoint = true;
                else if (!data.Aircraft.OnGround && altitude <= 1000 && seconds >= 5)
                    logPoint = true;
                else if (!data.Aircraft.OnGround && altitude > 1000 && seconds >= 30 && Math.Abs((data.Aircraft.TrueAltitude - lastPoint.Altitude).TotalFeet) > 1000)
                    logPoint = true;
                else if (!data.Aircraft.OnGround && altitude > 1000 && seconds >= 30 && Math.Abs(FSMath.CalculateHeading(lastPoint.Heading, data.Aircraft.Heading)) >= 2)
                    logPoint = true;
                else if (!data.Aircraft.OnGround && altitude > 1000 && seconds >= 300)
                    logPoint = true;
            }

            if (logPoint)
                points.Add(point);


        }
      
        public void LogError(SimulatorData data, string errorMsg)
        {
            var point = GetFlightPoint(data);

            var error = new FlightError()
            {
                ErrorDateTime = DateTime.UtcNow,
                ErrorMessage = errorMsg,
                FlightPoint = point,
            };

            errors.Add(error);
        }

        public void EndBaton(SimulatorData data, Airport airport, FlightStatus status, bool crashed, EnrouteData eData)
        {
            IsStarted = false;

            EndLocation = new Location()
            {
                InternetDateTime = InternetDateTime.GetNTPTime(),
                SystemDateTime = DateTime.UtcNow,
                FSLocalTime = data.Simulator.DateTimeLocal,
                FSUTCTime = data.Simulator.DateTimeZulu,
                GrossWeight = data.Aircraft.Weight,
                FuelWeight = data.Aircraft.FuelWeight,
                Airport = airport,
                Weather = data.Weather,
                Position = data.Aircraft.Position,
            };

            EnrouteData = eData;
        }

        private FlightPoint GetFlightPoint(SimulatorData data)
        {
            var point = new FlightPoint()
            {
                Altitude = data.Aircraft.TrueAltitude,
                Bank = data.Aircraft.Bank,
                Fuel = data.Aircraft.FuelWeight,
                GS = data.Aircraft.GroundSpeed,
                Heading = data.Aircraft.Heading,
                IAS = data.Aircraft.IndicatedAirspeed,
                Mach = data.Aircraft.Mach,
                OnGround = data.Aircraft.OnGround,
                Pitch = data.Aircraft.Pitch,
                PointDateTime = DateTime.UtcNow,
                Position = data.Aircraft.Position,
                TAS = data.Aircraft.TrueAirspeed,
                VS = data.Aircraft.VerticalSpeed,
                WindDirection = data.Weather.WindDirection,
                WindSpeed = data.Weather.WindSpeed
            };

            return point;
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
        public GeoPosition Position { get; set; }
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

    internal class FlightPoint
    {
        public DateTime PointDateTime { get; set; }
        public GeoPosition Position { get; set; }
        public Altitude Altitude { get; set; }
        public Velocity VS { get; set; }
        public Velocity GS { get; set; }
        public Velocity TAS { get; set; }
        public Velocity IAS { get; set; }
        public Velocity Mach { get; set; }
        public Mass Fuel { get; set; }
        public double WindDirection { get; set; }
        public Velocity WindSpeed { get; set; }
        public double Pitch { get; set; }
        public double Bank { get; set; }
        public bool OnGround { get; set; }
        public double Heading { get; set; }
    }

    internal class FlightError
    {
        public DateTime ErrorDateTime { get; set; }
        public FlightPoint FlightPoint { get; set; }
        public string ErrorMessage { get; set; }
    }

    internal class EnrouteData
    {
        public Velocity MaxGS { get; set; }
        public Velocity MaxIAS { get; set; }
        public Altitude MaxAlt { get; set; }
        public Velocity MaxMach { get; set; }
        public Distance FlightDistance { get; set; }
        public TimeSpan OverspeedTime { get; set; }
        public TimeSpan InvertedTime { get; set; }
        public int OverspeedCount { get; set; }
        public int InvertedCount { get; set; }
        

    }
}
