using System;

namespace EW.FlightSimulator.Common.Units
{
    /// <summary>
    /// Distance Value Type
    /// </summary>

    public struct Distance : IEquatable<Distance>, IComparable<Distance>
    {
        // holds the actual distance in metres
        private readonly double metres;

        // Constants to do the distance conversions
        private const double METRES_PER_NAUTICAL_MILE = 1852;
        private const double METRES_PER_STATUTE_MILE = 1609.34;
        private const double METRES_PER_KILOMETRE = 1000;
        private const double METRES_PER_YARD = 0.9144;
        private const double METRES_PER_FOOT = 0.3048;
        private const double METRES_PER_INCH = 0.0254;
        private const double METRES_PER_CENTIMETRE = 0.01;

        /// <summary>
        /// Returns the distance in Nautical Miles
        /// </summary>
        public double TotalNauticalMiles 
            => metres / METRES_PER_NAUTICAL_MILE;

        /// <summary>
        /// Returns the distance in Statute Miles
        /// </summary>
        public double TotalStatuteMiles 
            => metres / METRES_PER_STATUTE_MILE;

        /// <summary>
        /// Returns the distance in Kilometers
        /// </summary>
        public double TotalKilometres 
            => metres / METRES_PER_KILOMETRE;

        /// <summary>
        /// Returns the distance in Metres
        /// </summary>
        public double TotalMetres 
            => metres;

        /// <summary>
        /// Returns the distance in Yards
        /// </summary>
        public double TotalYards 
            => metres / METRES_PER_YARD;

        /// <summary>
        /// Returns the distance in Feet
        /// </summary>
        public double TotalFeet 
            => metres / METRES_PER_FOOT; 

        /// <summary>
        /// Returns the distance in Inches
        /// </summary>
        public double TotalInches 
            => metres / METRES_PER_INCH;

        /// <summary>
        /// Returns the distance in centimetres
        /// </summary>
        public double TotalCentimetres 
            => metres / METRES_PER_CENTIMETRE;


        /// <summary>
        /// Initializes a new Distance
        /// </summary>
        /// <param name="metres">Initial Distance in Metres</param>
        public Distance(double metres)
            => this.metres = metres;

        /// <summary>
        /// Outputs the Distance as the raw distance in metres
        /// </summary>
        /// <returns>Current Distance value in metres</returns>
        public override string ToString() 
            => $"{metres:N1} Metres";

        public static Distance operator -(Distance left, Distance right)
            => new Distance(left.metres - right.metres);

        public static Distance operator +(Distance left, Distance right)
            => new Distance(left.metres + right.metres);
        
        /// <summary>
        /// Create a Distance using an implicit operator
        /// </summary>
        /// <param name="metres">Inital value in metres</param>
        public static implicit operator Distance(double metres) 
            => new Distance(metres);

        /// <summary>
        /// Returns a distance given an input of Nautical Miles
        /// </summary>
        /// <param name="nauticalMiles">Distance given in Nautical Miles</param>
        /// <returns>Distance value</returns>
        public static Distance FromNauticalMiles(double nauticalMiles) 
            => new Distance(nauticalMiles * METRES_PER_NAUTICAL_MILE);

        /// <summary>
        /// Returns a distance given an input of Statute Miles
        /// </summary>
        /// <param name="statuteMiles">Distance given in Statute Miles</param>
        /// <returns>Distance value</returns>
        public static Distance FromStatuteMiles(double statuteMiles) 
            => new Distance(statuteMiles * METRES_PER_STATUTE_MILE);

        /// <summary>
        /// Returns a distance given an input of Kilometers
        /// </summary>
        /// <param name="kilometres">Distance given in Kilometres</param>
        /// <returns>Distance value</returns>
        public static Distance FromKilometres(double kilometres) 
            => new Distance(kilometres * METRES_PER_KILOMETRE);

        /// <summary>
        /// Returns a distance given an input of Metres
        /// </summary>
        /// <param name="metres">Distance given in Metres</param>
        /// <returns>Distance value</returns>
        public static Distance FromMetres(double metres) 
            => new Distance(metres);

        /// <summary>
        /// Returns a distance given an input of Yards
        /// </summary>
        /// <param name="yards">Distance given in Yards</param>
        /// <returns>Distance value</returns>
        public static Distance FromYards(double yards) 
            => new Distance(yards * METRES_PER_YARD);

        /// <summary>
        /// Returns a distance given an input of Feet
        /// </summary>
        /// <param name="feet">Distance given in Feet</param>
        /// <returns>Distance value</returns>
        public static Distance FromFeet(double feet) 
            => new Distance(feet * METRES_PER_FOOT);

        /// <summary>
        /// Returns a distance given an input of Inches
        /// </summary>
        /// <param name="inches">Distance given in Inches</param>
        /// <returns>Distance value</returns>
        public static Distance FromInches(double inches) 
            => new Distance(inches * METRES_PER_INCH);

        /// <summary>
        /// Returns a distance given an input of Feet and Inches
        /// </summary>
        /// <param name="feet">Feet portion of Distance Given (Must be positive)</param>
        /// <param name="inches">Inches portion of Distance Given (Must be postive)</param>
        /// <returns>Distance value</returns>
        /// <exception cref="ArgumentOutOfRangeException">Either the feet or inches is negative or inches is greater than 12</exception>
        public static Distance FromFeetAndInches(double feet, double inches)
        {
            if (feet < 0) throw new ArgumentOutOfRangeException("feet", "Feet cannot be below zero");
            if (inches < 0) throw new ArgumentOutOfRangeException("inches", "Feet cannot be below zero");
            if (inches > 12) throw new ArgumentOutOfRangeException("inches", "Inches cannot be greater than 12");

            return new Distance(((feet * 12) + inches) * METRES_PER_INCH);
        }

        /// <summary>
        /// Returns a distance given an input of Centimetres
        /// </summary>
        /// <param name="centimetres">Distance given in Centimetres</param>
        /// <returns>Distance value</returns>
        public static Distance FromCentimetres(double centimetres) 
            => new Distance(centimetres * METRES_PER_CENTIMETRE);

        
        /// <summary>
        /// Determines if two distances are equal
        /// </summary>
        /// <param name="left">The first distance to compare</param>
        /// <param name="right">The second distance to compare</param>
        /// <returns>true if left equals right; otherwise, false</returns>
        public static bool operator ==(Distance left, Distance right) 
            => (ReferenceEquals(left, null) && ReferenceEquals(right, null)) ||
            (!ReferenceEquals(left, null) && left.Equals(right));

        /// <summary>
        /// Determines if two distances are not equal
        /// </summary>
        /// <param name="left">The first distance to compare</param>
        /// <param name="right">The second distance to compare</param>
        /// <returns>true if left does not equals right; otherwise, false</returns>
        public static bool operator !=(Distance left, Distance right) 
            => !(left == right);

        /// <summary>
        /// Returns a value indicating whether this instance and a specified System.Object represent the same type and value.
        /// </summary>
        /// <param name="obj">The object to compare with this instance.</param>
        /// <returns>true if value is a Distance and equal to this instance; otherwise, false.</returns>
        public override bool Equals(object obj) 
            => obj is Distance && Equals((Distance)obj);

        /// <summary>
        /// Returns the hash code of the distance in metres
        /// </summary>
        /// <returns>A 32-bit signed integer hash code.</returns>
        public override int GetHashCode() 
            => metres.GetHashCode();

        /// <summary>
        /// Returns a value indicating whether this instance and a specified Distance represent the same value.
        /// </summary>
        /// <param name="other">The Distance to compare with this instance.</param>
        /// <returns>true if value equal to this instance; otherwise, false.</returns>
        public bool Equals(Distance other) 
            => other != null && metres == other.metres;


        public int CompareTo(Distance other) 
            => metres.CompareTo(other.metres);

    }
}
