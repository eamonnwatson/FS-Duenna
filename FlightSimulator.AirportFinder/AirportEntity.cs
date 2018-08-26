namespace EW.FlightSimulator.AirportFinder
{
    /// <summary>
    /// Airport Entity object for each airport listed in database file
    /// </summary>
    class AirportEntity
    {
        /// <summary>
        /// ICAO code of airport
        /// </summary>
        public string ICAO { get; set; }

        /// <summary>
        /// Name of airport
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Country airport is in
        /// </summary>
        public string Country { get; set; }

        /// <summary>
        /// State airport is in (if any)
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// City airport is in
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// Latitude of the airport reference point (in decimal)
        /// </summary>
        public double Latitude { get; set; }

        /// <summary>
        /// Longitude of the airport reference point (in decimal)
        /// </summary>
        public double Longitude { get; set; }

        /// <summary>
        /// Altitude of the airport reference point (in feet)
        /// </summary>
        public int Altitude { get; set; }

        /// <summary>
        /// Does this exact airport exist in default FS9 database
        /// </summary>
        public bool InFS9 { get; set; }

        /// <summary>
        /// Does this exact airport exist in default FSX database
        /// </summary>
        public bool InFSX { get; set; }

        /// <summary>
        /// Does this exact airport exist in default P3D Version 1 database
        /// </summary>
        public bool InP3DV1 { get; set; }

        /// <summary>
        /// Does this exact airport exist in default P3D Version 2 database
        /// </summary>
        public bool InP3DV2 { get; set; }

        /// <summary>
        /// Does this exact airport exist in default P3D Version 3 database
        /// </summary>
        public bool InP3DV3 { get; set; }

        /// <summary>
        /// Does this exact airport exist in default P3D Version 4 database
        /// </summary>
        public bool InP3DV4 { get; set; }
    }
}
