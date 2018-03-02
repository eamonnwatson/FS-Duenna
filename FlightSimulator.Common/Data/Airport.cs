using EW.FlightSimulator.Common.Enums;
using EW.FlightSimulator.Common.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Data
{
    public sealed class Airport
    {
        /// <summary>
        /// ICAO name of the airport
        /// </summary>
        public string ICAO { get; set; }

        /// <summary>
        /// Name of the airport as given in Flight Simulator
        /// </summary>
        public string AirportName { get; set; }

        /// <summary>
        /// Latitude/Longtitude of airport
        /// </summary>
        public GeoPosition Position { get; set; }

        /// <summary>
        /// Country of airport
        /// </summary>
        public string Country { get; set; }

        /// <summary>
        /// State of Airport
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// City of airport
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// Altitude of airport
        /// </summary>
        public Altitude Altitude { get; set; }


        /// <summary>
        /// Returns a null airport called XXXX located at 0,0.
        /// This will prevent exceptions should the airport not be loaded.
        /// </summary>
        public static Airport NullAirport
            => new Airport() { ICAO = "XXXX", AirportName = "NO AIRPORTS", Altitude = 0, City = "NOWHERE", Country = "NOWHERE", State = "NOWHERE", Position = new GeoPosition(0, 0) };

        /// <summary>
        /// Will give the Airport name and ICAO code
        /// </summary>
        /// <returns>ICAO (Airport Name)</returns>
        public override string ToString() 
            => string.Format("{0} ({1})", ICAO, AirportName);

        public override int GetHashCode()
            => string.Format("{0}-{1}-{2}-{3}-{4}-{5}", ICAO, AirportName, Position, Country, State, City).GetHashCode();
        
    }

}
