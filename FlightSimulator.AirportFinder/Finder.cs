using EW.FlightSimulator.AirportFinder.Properties;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Enums;
using EW.FlightSimulator.Common.Units;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;

namespace EW.FlightSimulator.AirportFinder
{
    /// <summary>
    /// Utility to find local airport based on a given set of co-ordinates
    /// Used for the Duenna Application mainly
    /// </summary>
    public static class Finder
    {
        private static object lockFinder = new object();

        private static byte[] fs9Airports = Resources.airportsFS9;
        private static byte[] fsxAirports = Resources.airportsFSX;
        private static byte[] p3dAirports = Resources.airportsP3D;

        private static List<Airport> airportList;
        private static DateTime lastUpdated = DateTime.MinValue;
        private static Airport lastAirport;
        private static FlightSimVersion? versionLoaded;
        private static long msLastRun;

        private const int INTERVAL = 30;

        #region Properties

        /// <summary>
        /// Returns the current DLL Version.
        /// </summary>
        public static Version DLLVersion { get { return Assembly.GetExecutingAssembly().GetName().Version; } }

        /// <summary>
        /// Returns the version of the database included in the DLL
        /// Will be null if the airport database has not been loaded yet.
        /// </summary>
        public static Version AirportDBVersion { get; private set; }

        /// <summary>
        /// The DateTime the airport database was compiled
        /// Will be blank if the airport database has not been loaded yet.
        /// </summary>
        public static DateTime AirportDBDateTime { get; private set; }

        /// <summary>
        /// The length of time in milliseconds it took to get the airport on the last run
        /// </summary>
        public static long LastRunTime { get { return msLastRun; } }

        #endregion

        /// <summary>
        /// Loads the airports into a local variable
        /// </summary>
        private static void LoadAirports(FlightSimVersion FlightSimVersion)
        {

            /****************************************************************************************
            Steam Input Format
            Item 1 - Decimal - Airport Database Version
            Item 2 - DateTime - DateTime of File Generation
            Item 3 - Int32 - Number of Airports

            What follows is for each and every airport
            Item 1 - String - ICAO code
            Item 2 - String - Airport Name
            Item 3 - String - Airport Country
            Item 4 - String - Airport State
            Item 5 - String - Airport City
            Item 6 - Double - Airport Latitude
            Item 7 - Double - Airport Longtitude
            ****************************************************************************************/

            airportList = new List<Airport>();

            MemoryStream ms;

            switch (FlightSimVersion)
            {
                case FlightSimVersion.FS9:
                    ms = new MemoryStream(fs9Airports);
                    break;
                case FlightSimVersion.P3Dv1:
                case FlightSimVersion.P3Dv2:
                case FlightSimVersion.P3Dv3:
                case FlightSimVersion.P3Dv4:
                    ms = new MemoryStream(p3dAirports);
                    break;
                case FlightSimVersion.FSX:
                case FlightSimVersion.FSX_SE:
                case FlightSimVersion.UNKNOWN:
                default:
                    ms = new MemoryStream(fsxAirports);
                    break;
            }

            using (ms)
            {
                using (BinaryReader br = new BinaryReader(ms))
                {
                    AirportDBVersion = new Version(br.ReadDouble().ToString("0.0"));
                    AirportDBDateTime = DateTime.FromBinary(br.ReadInt64());

                    int count = br.ReadInt32();

                    for (int i = 0; i < count; i++)
                    {
                        Airport airport = new Airport
                        {
                            ICAO = br.ReadString(),
                            AirportName = br.ReadString(),
                            Country = br.ReadString(),
                            State = br.ReadString(),
                            City = br.ReadString()
                        };
                        double longitude = br.ReadDouble();
                        double latitude = br.ReadDouble();
                        airport.Position = new GeoPosition(latitude, longitude);

                        airportList.Add(airport);
                    }

                }
            }

            versionLoaded = FlightSimVersion;
        }

        /// <summary>
        /// Will find the closest airport to the give set of co-ordinates using the default airports for given flight simulator.
        /// Will return the same airport if called again within 30 seconds.  Use Force if you MUST have it do a full check again.
        /// </summary>
        /// <param name="position">The current position you wish to find an Airport near</param>
        /// <param name="version">The current Flightsim version you are using</param>
        /// <param name="force">Force a full check</param>
        /// <returns>The closest Airport</returns>
        public static Airport FindClosestAirport(GeoPosition position, FlightSimVersion version, bool force = false)
        {
            lock (lockFinder)
            {
                var sw = new Stopwatch();

                // If the airport list is empty or the version asked for is different then the one loaded, load the airports.
                if (airportList == null || versionLoaded != version)
                    LoadAirports(version);

                // If its been less than interval and the last airport is not null and we aren't being forced into a check
                // then don't check for the cloest airport but update the last airport it found with current distance and bearing.
                if ((DateTime.UtcNow - lastUpdated).TotalSeconds < INTERVAL && lastAirport != null && !force)
                {
                    lastAirport.Distance = position.DistanceTo(lastAirport.Position);
                    lastAirport.Bearing = position.BearingTo(lastAirport.Position);
                    lastAirport.DirectionFrom = position.DirectionFrom(lastAirport.Bearing);
                    return lastAirport;
                }

                // if the airport list is null (which is never should be) but if it is return null, it will be up to other software to determine
                // what to do about this.
                if (airportList == null)
                    return default(Airport);

                // updates the distance for every airport (this is where the time will go).  After which list is sorted.
                airportList.ForEach(a => a.Distance = a.Position.DistanceTo(position));
                var result = airportList.OrderBy(airport => airport.Distance);

                // get the airport at the top of the list which should be the closest.
                var closestAirport = result.FirstOrDefault();

                // if this is a null value (once again it never should be) return a null.
                if (closestAirport == null)
                    return default(Airport);

                // updates the bearing and direction (cardinal) from for the airport
                closestAirport.Bearing = position.BearingTo(closestAirport.Position);
                closestAirport.DirectionFrom = position.DirectionFrom(closestAirport.Bearing);

                // Set the last airport to be equal to the closest airport and set the last time it was updated to now.
                lastAirport = closestAirport;
                lastUpdated = DateTime.UtcNow;

                msLastRun = sw.ElapsedMilliseconds;
                sw.Stop();

                return closestAirport;
            }
        }
    }
}
