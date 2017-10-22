using EW.FlightSimulator.Common.Enums;
using EW.FlightSimulator.Common.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Data
{
    public class Airport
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
        /// Distance airport is from a given position in the Finder
        /// </summary>
        public Distance Distance { get; set; }

        /// <summary>
        /// Bearing of the airport from a given position in the Finder
        /// </summary>
        public double Bearing { get; set; }

        /// <summary>
        /// Cardinal Direction from the airport from a given position in the Finder
        /// </summary>
        public Cardinal DirectionFrom { get; set; }

        /// <summary>
        /// Will give the Airport name and ICAO code
        /// </summary>
        /// <returns>ICAO (Airport Name)</returns>
        public override string ToString()
        {
            return string.Format("{0} ({1})", ICAO, AirportName);
        }

    }
}
