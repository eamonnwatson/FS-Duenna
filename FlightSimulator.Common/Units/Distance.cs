using System;

namespace EW.FlightSimulator.Common.Units
{
    /// <summary>
    /// Distance Value Type
    /// </summary>
    public struct Distance : IComparable, IComparable<Distance>, IEquatable<Distance>
    {
        // holds the actual distance in metres
        private readonly double _distance;

        // Constants to do the distance conversions
        private const double METRES_PER_NAUTICAL_MILE = 1852;
        private const double METRES_PER_STATUTE_MILE = 1609.34;
        private const double METRES_PER_KILOMETRE = 1000;
        private const double METRES_PER_YARD = 0.9144;
        private const double METRES_PER_FOOT = 0.3048;
        private const double METRES_PER_INCH = 0.0254;
        private const double METRES_PER_CENTIMETRE = 0.01;

        #region PARAMETERS
        /// <summary>
        /// Returns the distance in Nautical Miles
        /// </summary>
        public double TotalNauticalMiles { get { return _distance / METRES_PER_NAUTICAL_MILE; } }

        /// <summary>
        /// Returns the distance in Statute Miles
        /// </summary>
        public double TotalStatuteMiles { get { return _distance / METRES_PER_STATUTE_MILE; } }

        /// <summary>
        /// Returns the distance in Kilometers
        /// </summary>
        public double TotalKilometres { get { return _distance / METRES_PER_KILOMETRE; } }

        /// <summary>
        /// Returns the distance in Metres
        /// </summary>
        public double TotalMetres { get { return _distance; } }

        /// <summary>
        /// Returns the distance in Yards
        /// </summary>
        public double TotalYards { get { return _distance / METRES_PER_YARD; } }

        /// <summary>
        /// Returns the distance in Feet
        /// </summary>
        public double TotalFeet { get { return _distance / METRES_PER_FOOT; } }

        /// <summary>
        /// Returns the distance in Inches
        /// </summary>
        public double TotalInches { get { return _distance / METRES_PER_INCH; } }

        /// <summary>
        /// Returns the distance in centimetres
        /// </summary>
        public double TotalCentimetres { get { return _distance / METRES_PER_CENTIMETRE; } }

        #endregion

        /// <summary>
        /// Initializes a new Distance
        /// </summary>
        /// <param name="metres">Initial Distance in Metres</param>
        public Distance(double metres)
        {
            _distance = metres;
        }

        /// <summary>
        /// Outputs the Distance as the raw distance in metres
        /// </summary>
        /// <returns>Current Distance value in metres</returns>
        public override string ToString()
        {
            return string.Format($"{_distance} Metres", _distance);
        }

        #region STATIC OPERATIONS
        /// <summary>
        /// Create a Distance using an implicit operator
        /// </summary>
        /// <param name="d">Inital value in metres</param>
        public static implicit operator Distance(double d)
        {
            return new Distance(d);
        }

        /// <summary>
        /// Returns a distance given an input of Nautical Miles
        /// </summary>
        /// <param name="nauticalMiles">Distance given in Nautical Miles</param>
        /// <returns>Distance value</returns>
        public static Distance FromNauticalMiles(double nauticalMiles)
        {
            return new Distance(nauticalMiles * METRES_PER_NAUTICAL_MILE);
        }

        /// <summary>
        /// Returns a distance given an input of Statute Miles
        /// </summary>
        /// <param name="statuteMiles">Distance given in Statute Miles</param>
        /// <returns>Distance value</returns>
        public static Distance FromStatuteMiles(double statuteMiles)
        {
            return new Distance(statuteMiles * METRES_PER_STATUTE_MILE);
        }

        /// <summary>
        /// Returns a distance given an input of Kilometers
        /// </summary>
        /// <param name="kilometres">Distance given in Kilometres</param>
        /// <returns>Distance value</returns>
        public static Distance FromKilometres(double kilometres)
        {
            return new Distance(kilometres * METRES_PER_KILOMETRE);
        }

        /// <summary>
        /// Returns a distance given an input of Metres
        /// </summary>
        /// <param name="metres">Distance given in Metres</param>
        /// <returns>Distance value</returns>
        public static Distance FromMetres(double metres)
        {
            return new Distance(metres);
        }

        /// <summary>
        /// Returns a distance given an input of Yards
        /// </summary>
        /// <param name="yards">Distance given in Yards</param>
        /// <returns>Distance value</returns>
        public static Distance FromYards(double yards)
        {
            return new Distance(yards * METRES_PER_YARD);
        }

        /// <summary>
        /// Returns a distance given an input of Feet
        /// </summary>
        /// <param name="feet">Distance given in Feet</param>
        /// <returns>Distance value</returns>
        public static Distance FromFeet(double feet)
        {
            return new Distance(feet * METRES_PER_FOOT);
        }

        /// <summary>
        /// Returns a distance given an input of Inches
        /// </summary>
        /// <param name="inches">Distance given in Inches</param>
        /// <returns>Distance value</returns>
        public static Distance FromInches(double inches)
        {
            return new Distance(inches * METRES_PER_INCH);
        }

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
        {
            return new Distance(centimetres * METRES_PER_CENTIMETRE);
        }

        #endregion

        #region Equality
        /// <summary>
        /// Determines if two distances are equal
        /// </summary>
        /// <param name="left">The first distance to compare</param>
        /// <param name="right">The second distance to compare</param>
        /// <returns>true if left equals right; otherwise, false</returns>
        public static bool operator ==(Distance left, Distance right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Determines if two distances are not equal
        /// </summary>
        /// <param name="left">The first distance to compare</param>
        /// <param name="right">The second distance to compare</param>
        /// <returns>true if left does not equals right; otherwise, false</returns>
        public static bool operator !=(Distance left, Distance right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Returns a value indicating whether this instance and a specified System.Object represent the same type and value.
        /// </summary>
        /// <param name="obj">The object to compare with this instance.</param>
        /// <returns>true if value is a Distance and equal to this instance; otherwise, false.</returns>
        public override bool Equals(object obj)
        {
            if (obj is Distance)
                return Equals((Distance)obj);
            else
                return false;
        }

        /// <summary>
        /// Returns the hash code of the distance in metres
        /// </summary>
        /// <returns>A 32-bit signed integer hash code.</returns>
        public override int GetHashCode()
        {
            return _distance.GetHashCode();
        }

        #region IEquatable<Distance>
        /// <summary>
        /// Returns a value indicating whether this instance and a specified Distance represent the same value.
        /// </summary>
        /// <param name="other">The Distance to compare with this instance.</param>
        /// <returns>true if value equal to this instance; otherwise, false.</returns>
        public bool Equals(Distance other)
        {
            return _distance == other._distance;
        }

        #endregion
        #endregion

        #region Comparison
        /// <summary>
        /// Returns a value indicating whether a specified Distance is less than another specified Distance.
        /// </summary>
        /// <param name="left">The first distance to compare</param>
        /// <param name="right">The second distance to compare</param>
        /// <returns>true if left is less than right; otherwise, false.</returns>
        public static bool operator <(Distance left, Distance right)
        {
            return left._distance < right._distance;
        }

        /// <summary>
        /// Returns a value indicating whether a specified Distance is less than or equal to another specified Distance.
        /// </summary>
        /// <param name="left">The first distance to compare</param>
        /// <param name="right">The second distance to compare</param>
        /// <returns>true if left is less than or equal to right; otherwise, false.</returns>
        public static bool operator <=(Distance left, Distance right)
        {
            return left._distance <= right._distance;
        }

        /// <summary>
        /// Returns a value indicating whether a specified Distance is greater than another specified Distance.
        /// </summary>
        /// <param name="left">The first distance to compare</param>
        /// <param name="right">The second distance to compare</param>
        /// <returns>true if left is greater than right; otherwise, false.</returns>
        public static bool operator >(Distance left, Distance right)
        {
            return left._distance > right._distance;
        }

        /// <summary>
        /// Returns a value indicating whether a specified Distance is greater than or equal to another specified Distance.
        /// </summary>
        /// <param name="left">The first distance to compare</param>
        /// <param name="right">The second distance to compare</param>
        /// <returns>true if left is greater than or equal to right; otherwise, false.</returns>
        public static bool operator >=(Distance left, Distance right)
        {
            return left._distance >= right._distance;
        }

        #region IComparable<Distance>
        /// <summary>
        /// Compares this instance to a specified Distance object.
        /// </summary>
        /// <param name="other">The object to compare with this instance.</param>
        /// <returns>A signed number indicating the relative values of this instance and value.Return Value Meaning Less than zero This instance is less than value. Zero This instance is equal to value. Greater than zero This instance is greater than value.</returns>
        public int CompareTo(Distance other)
        {
            return _distance.CompareTo(other._distance);
        }
        #endregion

        #region IComparable
        /// <summary>
        /// Compares this instance to a specified System.Object.
        /// </summary>
        /// <param name="obj">The object to compare with this instance, or null.</param>
        /// <returns>A signed number indicating the relative values of this instance and value.Return Value Meaning Less than zero This instance is less than value. Zero This instance is equal to value. Greater than zero This instance is greater than value.-or- value is null.</returns>
        /// <exception cref="ArgumentException">value is not a Distance</exception>
        public int CompareTo(object obj)
        {
            if (obj == null)
                throw new ArgumentNullException("obj");
            if (!(obj is Distance))
                throw new ArgumentNullException("Expected Distance instance", "obj");
            return CompareTo((Distance)obj);
        }
        #endregion
        #endregion
    }
}
