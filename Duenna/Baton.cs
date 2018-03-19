using EW.Duenna.Enums;
using EW.Duenna.Interfaces;
using EW.Duenna.Util;
using EW.FlightSimulator.AirportFinder;
using EW.FlightSimulator.Common;
using EW.FlightSimulator.Common.Configuration;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;
using EW.FlightSimulator.Common.Units;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna
{
    class Baton
    {

        private IList<Velocity> iasPoints;
        private IList<Velocity> gsPoints;
        private IList<Altitude> altPoints;
        private IList<Altitude> altAGLPoints;
        private IList<Velocity> hwPoints;
        private DateTime listLastPointDateTime;
        private string validationID;
        private List<FlightError> errors;
        private List<FlightPoint> flightpoints;
        private LimitedStack<FlightPoint> lastpoints;
        private AirportFinder airportFinder;
        private List<ITracker> trackers;
        private ILogger logger = NullLogger.Instance;

        public bool IsStarted { get; private set; } = false;
        public bool AutoBaton { get; set; } = false;
        public bool DisableAP { get; set; } = false;
        public Version DuennaVersion { get; private set; }
        public bool IsCompleted { get; private set; } = false;
        public FlightStatus FlightStatus { get; private set; } = FlightStatus.VALID;
        public IReadOnlyCollection<FlightError> Errors => errors;
        public IReadOnlyCollection<FlightPoint> FlightPoints => flightpoints;
        public IReadOnlyCollection<FlightPoint> LastPoints => lastpoints;
        public Sim FlightSimulator { get; private set; }
        public AircraftData Aircraft { get; private set; }
        public Location StartLocation { get; private set; }
        public Location EndLocation { get; private set; }
        public EnrouteData EnrouteData { get; private set; }

        //public string StartingAircraftConfig { get; private set; }
        //public string StartingSimConfig { get; private set; }
        //public string EndingAircraftConfig { get; private set; }
        //public string EndingSimConfig { get; private set; }
        //public Diff.Item[] SimConfigDiff { get; private set; }
        //public Diff.Item[] AircraftConfigDiff { get; private set; }

        public Baton(Version version, AirportFinder finder)
        {
            DuennaVersion = version;
            airportFinder = finder;

            errors = new List<FlightError>();
            flightpoints = new List<FlightPoint>();
            lastpoints = new LimitedStack<FlightPoint>(50);

            iasPoints = new List<Velocity>();
            gsPoints = new List<Velocity>();
            altPoints = new List<Altitude>();
            altAGLPoints = new List<Altitude>();
            hwPoints = new List<Velocity>();
            trackers = new List<ITracker>();
        }

        public void AddTracker(ITracker tracker)
            => trackers.Add(tracker);

        public void AttachLogger(ILogger logger)
            => this.logger = logger;

        public void EndBaton(FSData data, FlightStatus status, EnrouteData eData)
        {
            IsStarted = false;

            LogPoint(data);

            // force a current closest airport
            var airport = airportFinder.FindClosestAirport(data.Aircraft.Position, data.Simulator.SimulatorVersion, true);

            if (data.Simulator.IsCrashed)
                LogError(data, $"Aircraft Crashed {data.Aircraft.Position.DistanceTo(airport.Position).TotalNauticalMiles:N1}nm {data.Aircraft.Position.DirectionFrom(airport.Position)} of {airport.ICAO}");
            
            data.Aircraft.AircraftConfig.UpdateConfig(true);
            data.Simulator.SimulatorVersion.SimulatorConfig.Parse(true);

            //EndingAircraftConfig = data.Aircraft.AircraftConfig.ConfigFileContents;
            //EndingSimConfig = data.Simulator.SimulatorVersion.SimulatorConfig.ConfigFileContents;

            //SimConfigDiff = Diff.DiffText(StartingSimConfig, EndingSimConfig, true, true, true);
            //AircraftConfigDiff = Diff.DiffText(StartingAircraftConfig, EndingAircraftConfig, true, true, true);

            //if (SimConfigDiff.Length > 0)
            //{
            //    if (status < FlightStatus.CAUTION)
            //        status = FlightStatus.CAUTION;

            //    LogError(data, $"Flight Simulator Config file appears to have been altered [Last Written:{data.Simulator.SimulatorVersion.SimulatorConfig.ConfigFile.LastWriteTimeUtc.ToLongString()}]");
            //}

            //if (AircraftConfigDiff.Length > 0)
            //{
            //    if (status < FlightStatus.CAUTION)
            //        status = FlightStatus.CAUTION;

            //    LogError(data, $"Aircraft.CFG file appears to have been altered [Last Written:{data.Aircraft.AircraftConfig.ConfigFileLastWriteTimeUtc.ToLongString()}]");
            //}

            FlightStatus = status;

            trackers.ForEach(a => a.StopTrackingAsync(data, airport, FlightStatus));

            EndLocation = new Location()
            {
                InternetDateTime = InternetDateTime.GetSystemTime(),
                SystemDateTime = DateTime.UtcNow,
                FSLocalTime = data.Simulator.DateTimeLocal,
                FSUTCTime = data.Simulator.DateTimeZulu,
                GrossWeight = data.Aircraft.Weight,
                FuelWeight = data.Aircraft.FuelWeight,
                Airport = airport,
                Weather = data.Weather,
                Position = data.Aircraft.Position,
                AirportDistance = airport.Position.DistanceTo(data.Aircraft.Position),
            };

            EnrouteData = eData;

            EnrouteData.AvgAlt = altPoints.Average(a => a.TotalFeet);
            EnrouteData.AvgAltAGL = altAGLPoints.Average(a => a.TotalFeet);
            EnrouteData.AvgGS = gsPoints.Average(a => a.TotalKnots);
            EnrouteData.AvgIAS = iasPoints.Average(a => a.TotalKnots);
            EnrouteData.AvgHW = hwPoints.Average(a => a.TotalKnots);

            logger.Log("Baton ended at " + airport.ICAO, true);

            Task.Run(async () => { EndLocation.InternetDateTime = await InternetDateTime.GetNTPTimeAsync(); IsCompleted = true; });

        }

        public void LogError(FSData data, string errorMsg)
        {
            var point = GetFlightPoint(data);

            var error = new FlightError()
            {
                ErrorDateTime = DateTime.UtcNow,
                ErrorMessage = errorMsg,
                FlightPoint = point,
            };

            logger.Log("Flight Error Logged : " + errorMsg);

            errors.Add(error);
        }

        public void LogPoint(FSData data)
        {
            trackers.ForEach(a => a.SendTrackingPointAsync(data));

            if ((DateTime.UtcNow - listLastPointDateTime).TotalSeconds >= 1)
            {
                iasPoints.Add(data.Aircraft.IndicatedAirspeed);
                gsPoints.Add(data.Aircraft.GroundSpeed);
                altPoints.Add(data.Aircraft.TrueAltitude);
                altAGLPoints.Add(data.Aircraft.TrueAltitude - data.Aircraft.GroundAltitude);
                hwPoints.Add(data.Weather.Headwind);
                listLastPointDateTime = DateTime.UtcNow;
            }           

            var point = GetFlightPoint(data);

            lastpoints.Push(point);

            // Log points
            // Every 2 second on ground
            // Every 5 seconds below 1000 ft AGL
            // Above 1000ft AGL when altitude changes by 1000 feet and 30 seconds
            // Above 1000ft AGL when heading changes by 2 degrees and 30 seconds
            // Every 5 minutes when on constant heading and altitude normally.

            var logPoint = false;

            if (FlightPoints.Count == 0)
                logPoint = true;
            else
            {
                var lastPoint = FlightPoints.Last();
                var seconds = (DateTime.UtcNow - lastPoint.PointDateTime).TotalSeconds;
                var altitude = (data.Aircraft.TrueAltitude - data.Aircraft.GroundAltitude).TotalFeet;
                var altitudeChange = Math.Abs((data.Aircraft.TrueAltitude - lastPoint.Altitude).TotalFeet);
                var headingChange = Math.Abs(FSMath.CalculateHeading(lastPoint.Heading, data.Aircraft.Heading));

                if (data.Aircraft.OnGround && seconds >= 2)
                    logPoint = true;
                else if (!data.Aircraft.OnGround && altitude <= 1000 && seconds >= 5)
                    logPoint = true;
                else if (!data.Aircraft.OnGround && altitude > 1000 && seconds >= 30 && altitudeChange > 1000)
                    logPoint = true;
                else if (!data.Aircraft.OnGround && altitude > 1000 && seconds >= 30 && headingChange >= 2)
                    logPoint = true;
                else if (!data.Aircraft.OnGround && altitude > 1000 && seconds >= 300)
                    logPoint = true;
            }

            if (logPoint)
            {
                logger.Log("Logging Point :" + point, true);
                flightpoints.Add(point);
            }

        }      

        public string GetBatonTime(string format, bool abbr = false)
        {
            if (StartLocation.InternetDateTime.Type == InternetDateTime.DateTimeType.INTERNET &&
                EndLocation.InternetDateTime.Type == InternetDateTime.DateTimeType.INTERNET)
                return (EndLocation.InternetDateTime.NetDateTime - StartLocation.InternetDateTime.NetDateTime).ToString(format) + (abbr ? " (I)" : " (INTERNET)");

            return (EndLocation.SystemDateTime - StartLocation.SystemDateTime).ToString(format) + (abbr ? " (S)" : " (SYSTEM)");

        }

        public string GetValidationID()
        {
            if (!string.IsNullOrEmpty(validationID))
                return validationID;

            var sb = new StringBuilder();

            sb.Append(StartLocation.SystemDateTime.ToString("yyyyMMddHHmmss"));
            sb.Append(EndLocation.SystemDateTime.ToString("yyyyMMddHHmmss"));
            sb.Append(StartLocation.Airport.ICAO);
            sb.Append(EndLocation.Airport.ICAO);
            sb.Append(StartLocation.GrossWeight.TotalKilograms.ToString("N1"));
            sb.Append(EndLocation.GrossWeight.TotalKilograms.ToString("N1"));
            sb.Append(StartLocation.Weather);
            sb.Append(EndLocation.Weather);
            sb.Append(Aircraft.Name);
            sb.Append(EnrouteData.FlightDistance.TotalNauticalMiles.ToString("N1"));
            sb.Append(EnrouteData.FlightTime.ToString("hh\\:mm\\:ss"));
            sb.Append(FlightStatus);

            using (var sha1 = SHA1.Create())
            {
                validationID = BitConverter.ToString(sha1.ComputeHash(Encoding.UTF8.GetBytes(sb.ToString()))).Replace("-", "").ToLower();
                return validationID;
            }
            
        }

        public void StartBaton(FSData data)
        {
            var airport = airportFinder.FindClosestAirport(data.Aircraft.Position, data.Simulator.SimulatorVersion, true);

            trackers.ForEach(a => a.StartTrackingAsync(data, airport));

            //StartingAircraftConfig = data.Aircraft.AircraftConfig.ConfigFileContents;
            //StartingSimConfig = data.Simulator.SimulatorVersion.SimulatorConfig.ConfigFileContents;

            FlightSimulator = new Sim()
            {
                FSUIPCVersion = data.Simulator.FSUIPCVersionHumanReadable,
                FSUIPCClientVersion = data.Simulator.FSUIPCClientDLLVersion,
                AirportFinderVersion = airportFinder.DLLVersion,
                AirportDatabaseVersion = airportFinder.AirportDBVersion,
                FlightSimulator = data.Simulator.SimulatorVersion,
                FSEXEVersion = data.Simulator.SimulatorVersion.FSEXEVersion,
                FSLocation = data.Simulator.SimulatorVersion.FlightSimulatorPath,
                CFGLocation = data.Simulator.SimulatorVersion.SimulatorConfig.ConfigFile.FullName,
                CFGLastUpdated = data.Simulator.SimulatorVersion.SimulatorConfig.ConfigFile.LastWriteTimeUtc,
                CFGFileSize = data.Simulator.SimulatorVersion.SimulatorConfig.ConfigFile.Length,
                CFGMessages = data.Simulator.SimulatorVersion.SimulatorConfig.Message
            };

            Aircraft = data.Aircraft;

            StartLocation = new Location()
            {
                InternetDateTime = InternetDateTime.GetSystemTime(),
                SystemDateTime = DateTime.UtcNow,
                FSLocalTime = data.Simulator.DateTimeLocal,
                FSUTCTime = data.Simulator.DateTimeZulu,
                GrossWeight = data.Aircraft.Weight,
                FuelWeight = data.Aircraft.FuelWeight,
                Airport = airport,
                Weather = data.Weather,
                Position = data.Aircraft.Position,
                AirportDistance = airport.Position.DistanceTo(data.Aircraft.Position),
            };

            Task.Run(async () => { StartLocation.InternetDateTime = await InternetDateTime.GetNTPTimeAsync(); });

            logger.Log("Baton started at " + airport.ICAO, true);

            LogPoint(data);

            IsStarted = true;
        }

        private FlightPoint GetFlightPoint(FSData data)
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
                WindSpeed = data.Weather.WindSpeed,
                HeadWind = data.Weather.Headwind,
                Stall = data.Aircraft.IsStall,
            };

            return point;
        }

    }

    class Location
    {
        public InternetDateTime InternetDateTime { get; set; }
        public DateTime SystemDateTime { get; set; }
        public DateTime FSLocalTime { get; set; }
        public DateTime FSUTCTime { get; set; }
        public Mass GrossWeight { get; set; }
        public Mass FuelWeight { get; set; }
        public Airport Airport { get; set; }
        public WeatherData Weather { get; set; }
        public GeoPosition Position { get; set; }
        public Distance AirportDistance { get; set; }
    }

    class Sim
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
        public ConfigMessage CFGMessages { get; set; }
        
    }

    class FlightPoint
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
        public Velocity HeadWind { get; set; }
        public double Pitch { get; set; }
        public double Bank { get; set; }
        public bool OnGround { get; set; }
        public double Heading { get; set; }
        public bool Stall { get; set; }

        public override string ToString()
        {
            return $"{Position.ToString(true, "s", 2)} : {Altitude.TotalFeet:N0} ft : {GS.TotalKnots:N0} kts : {Fuel.TotalKilograms:N0} kgs";
        }
    }

    class FlightError
    {
        public DateTime ErrorDateTime { get; set; }
        public FlightPoint FlightPoint { get; set; }
        public string ErrorMessage { get; set; }
    }

    class EnrouteData
    {
        public double MaxGs { get; set; }
        public double MinGs { get; set; }
        public Velocity MaxGS { get; set; }
        public Velocity MaxIAS { get; set; }
        public Altitude MaxAlt { get; set; }
        public Velocity MaxMach { get; set; }
        public Velocity AvgGS { get; set; }
        public Velocity AvgIAS { get; set; }
        public Altitude AvgAlt { get; set; }
        public Altitude AvgAltAGL { get; set; }
        public Velocity AvgHW { get; set; }
        public Distance FlightDistance { get; set; }
        public TimeSpan OverspeedTime { get; set; }
        public TimeSpan InvertedTime { get; set; }
        public TimeSpan FlightTime { get; set; }
        public TimeSpan MachTime { get; set; }
        public TimeSpan WepTime { get; set; }
        public int OverspeedCount { get; set; }
        public int InvertedCount { get; set; }
    }
}
