using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;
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
    public class AirportFinder
    {
        private object lockFinder = new object();

        private PredicateFactory predicateFactory = new PredicateFactory();
        private DateTime lastUpdated = DateTime.MinValue;
        private Airport lastAirport;
        private IFlightSim versionLoaded;
        private long msLastRun;
        private Dictionary<Airport, Distance> airports;

        private const int INTERVAL = 30;

        /// <summary>
        /// Returns the current DLL Version.
        /// </summary>
        public Version DLLVersion { get { return Assembly.GetExecutingAssembly().GetName(false).Version; } }

        /// <summary>
        /// Returns the version of the database included in the DLL
        /// Will be null if the airport database has not been loaded yet.
        /// </summary>
        public Version AirportDBVersion { get; private set; }

        /// <summary>
        /// The DateTime the airport database was compiled (UTC)
        /// Will be blank if the airport database has not been loaded yet.
        /// </summary>
        public DateTime AirportDBDateTime { get; private set; }

        /// <summary>
        /// The length of time in milliseconds it took to get the airport on the last run
        /// </summary>
        public long LastRunTime { get { return msLastRun; } }

        /// <summary>
        /// Loads the airports into a local variable
        /// </summary>
        private void LoadAirports(IFlightSim flightsimversion)
        {

            /****************************************************************************************
            Steam Input Format
            Item 1  - Decimal - Airport Database Version
            Item 2  - DateTime - DateTime of File Generation
            Item 3  - Int32 - Number of Airports

            What follows is for each and every airport
            Item 1  - String - ICAO code
            Item 2  - String - Airport Name
            Item 3  - String - Airport Country
            Item 4  - String - Airport State
            Item 5  - String - Airport City
            Item 6  - Double - Airport Latitude
            Item 7  - Double - Airport Longtitude
            Item 8  - Int32  - Airport Altitude
            Item 9  - Bool   - Airport in FS9
            Item 10 - Bool   - Airport in FSX
            Item 11 - Bool   - Airport in P3D V1
            Item 12 - Bool   - Airport in P3D V2
            Item 13 - Bool   - Airport in P3D V3
            Item 14 - Bool   - Airport in P3D V4
            ****************************************************************************************/
            var entitiyList = new List<AirportEntity>();

            using (var ms = new MemoryStream(Properties.Resources.airports))
            {
                using (BinaryReader br = new BinaryReader(ms))
                {
                    AirportDBVersion = new Version(br.ReadDouble().ToString("0.0"));
                    AirportDBDateTime = DateTime.FromBinary(br.ReadInt64());

                    int count = br.ReadInt32();

                    for (int i = 0; i < count; i++)
                    {
                        var airport = new AirportEntity
                        {
                            ICAO = br.ReadString(),
                            Name = br.ReadString(),
                            Country = br.ReadString(),
                            State = br.ReadString(),
                            City = br.ReadString(),
                            Longitude = br.ReadDouble(),
                            Latitude = br.ReadDouble(),
                            Altitude = br.ReadInt32(),
                            InFS9 = br.ReadBoolean(),
                            InFSX = br.ReadBoolean(),
                            InP3DV1 = br.ReadBoolean(),
                            InP3DV2 = br.ReadBoolean(),
                            InP3DV3 = br.ReadBoolean(),
                            InP3DV4 = br.ReadBoolean(),
                        };

                        entitiyList.Add(airport);
                    }
                }
            }

            airports = entitiyList.Where(predicateFactory.GetPredicate(flightsimversion)).Select(a => MapEntity(a)).ToDictionary(key => key, element => new Distance(0));

            versionLoaded = flightsimversion;
        }

        /// <summary>
        /// Will find the closest airport to the give set of co-ordinates using the default airports for given flight simulator.
        /// Will return the same airport if called again within 30 seconds.  Use Force if you MUST have it do a full check again.
        /// </summary>
        /// <param name="position">The current position you wish to find an Airport near</param>
        /// <param name="version">The current Flightsim version you are using</param>
        /// <param name="force">Force a full check</param>
        /// <returns>The closest Airport</returns>
        public Airport FindClosestAirport(GeoPosition position, IFlightSim version, bool force = false)
        {
            lock (lockFinder)
            {
                var sw = new Stopwatch();
                sw.Start();

                // If the airport list is empty or the version asked for is different then the one loaded, load the airports.
                // Will load FSX airport list if the version of flightsim is unrecognized.
                if (airports == null || versionLoaded != version)
                    LoadAirports(version);

                // If its been less than interval and the last airport is not null and we aren't being forced into a check
                // then don't check for the cloest airport but update the last airport it found with current distance and bearing.
                if ((DateTime.UtcNow - lastUpdated).TotalSeconds < INTERVAL && lastAirport != null && !force)
                {
                    //lastAirport.Distance = position.DistanceTo(lastAirport.Position);
                    //lastAirport.Bearing = position.BearingTo(lastAirport.Position);
                    //lastAirport.DirectionFrom = position.DirectionFrom(lastAirport.Bearing);
                    msLastRun = sw.ElapsedMilliseconds;
                    sw.Stop();

                    return lastAirport;
                }

                // if the airport list is null (which is never should be) but if it is return null, it will be up to other software to determine
                // what to do about this.
                if (airports == null)
                    return Airport.NullAirport;

                // updates the distance for every airport (this is where the time will go).  After which list is sorted.
                // Investigated wether or not to introduce multi-threading into this command however since there are only about 60,000
                // records, there was no appreciable gain.
                //Parallel.ForEach(airportList, a => a.Distance = a.Position.DistanceTo(position));
                //airportList.ForEach(a => a.Distance = a.Position.DistanceTo(position));
                foreach (var item in airports.ToList())
                {
                    airports[item.Key] = item.Key.Position.DistanceTo(position);
                }

                // sort the list by distance.
                //var result = airportList.OrderBy(airport => airport.Distance);
                var result = airports.OrderBy(a => a.Value).Select(a => a.Key);


                // get the airport at the top of the list which should be the closest.
                var closestAirport = result.FirstOrDefault();

                // if this is a null value (once again it never should be) return a null.
                if (closestAirport == null)
                    return Airport.NullAirport;

                // updates the bearing and direction (cardinal) from for the airport
                //closestAirport.Bearing = position.BearingTo(closestAirport.Position);
                //closestAirport.DirectionFrom = position.DirectionFrom(closestAirport.Bearing);

                // Set the last airport to be equal to the closest airport and set the last time it was updated to now.
                lastAirport = closestAirport;
                lastUpdated = DateTime.UtcNow;

                msLastRun = sw.ElapsedMilliseconds;
                sw.Stop();

                return closestAirport;
            }
        }
    
        /// <summary>
        /// Mapping function that takes an AiportEntity from database file and returns an Airport Object.
        /// </summary>
        /// <param name="entity">Airport Entity from database</param>
        /// <returns>Airport Objects</returns>
        private Airport MapEntity(AirportEntity entity)
        {
            return new Airport()
            {
                AirportName = entity.Name,
                City = entity.City,
                State = entity.State,
                Country = entity.Country,
                ICAO = entity.ICAO,
                Position = new GeoPosition(entity.Latitude, entity.Longitude),
                Altitude = entity.Altitude
            };
        }
    }
}
