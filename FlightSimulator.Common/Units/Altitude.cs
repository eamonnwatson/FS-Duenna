using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Units
{
    /// <summary>
    /// Altitude Value Type
    /// </summary>
    public struct Altitude : IComparable, IComparable<Altitude>, IEquatable<Altitude>
    {
        // holds the actual altitude in feet.
        private readonly double _altitude;

        private const double FEET_PER_METRE = 3.28084;

        #region PARAMETERS
        /// <summary>
        /// Returns the altitude in Feet
        /// </summary>
        public double TotalFeet { get { return _altitude; } }

        /// <summary>
        /// Returns the altitude in Metres
        /// </summary>
        public double TotalMetres { get { return _altitude / FEET_PER_METRE; } }
        #endregion

        #region CONSTRUCTOR
        /// <summary>
        /// Initializes a new Altitude value
        /// </summary>
        /// <param name="feet">Initial Altitude in Feet</param>
        public Altitude(double feet)
        {
            _altitude = feet;
        }
        #endregion

        /// <summary>
        /// Outputs the Altitude as the raw altitude in feet
        /// </summary>
        /// <returns>Current Altitude value in feet</returns>
        public override string ToString()
        {
            return string.Format($"{_altitude} Feet", _altitude);
        }

        #region STATIC OPERATIONS
        /// <summary>
        /// Create a Distance using an implicit operator
        /// </summary>
        /// <param name="d">Inital value in metres</param>
        public static implicit operator Altitude(double d)
        {
            return new Altitude(d);
        }

        /// <summary>
        /// Returns a altitude given an input of Feet
        /// </summary>
        /// <param name="feet">Altitude given in Feet</param>
        /// <returns>Altitude value</returns>
        public static Altitude FromFeet(double feet)
        {
            return new Altitude(feet);
        }

        /// <summary>
        /// Returns a altitude given an input of Metres
        /// </summary>
        /// <param name="metres">Altitude given in Metres</param>
        /// <returns>Altitude value</returns>
        public static Altitude FromMetres(double metres)
        {
            return new Altitude(metres * FEET_PER_METRE);
        }

        /// <summary>
        /// Calculates a pressure altitude
        /// </summary>
        /// <param name="altitude">Altitude value used in the calculation however must be TRUE altitude</param>
        /// <param name="pressure">Current pressure</param>
        /// <returns>Returns the pressure altitude </returns>
        public static Altitude GetPressureAltitude(Altitude altitude, Pressure pressure)
        {
            return new Altitude(((29.92 - pressure.TotalinHG) * 1000) + altitude.TotalFeet);
        }

        /// <summary>
        /// Calculates a density altitude
        /// </summary>
        /// <param name="altitude">Altitude value used in the calculation however must be TRUE altitude</param>
        /// <param name="pressure">Current pressure</param>
        /// <param name="temperature">Current Temperature</param>
        /// <returns>Returns the Density altitude </returns>
        public static Altitude GetDensityAltitude(Altitude altitude, Pressure pressure, Temperature temperature)
        {
            Altitude pressureAlt = GetPressureAltitude(altitude, pressure);
            return new Altitude(pressureAlt.TotalFeet + 118.8 * (temperature.Centigrade - (15 - 1.98 / 1000 * pressureAlt.TotalFeet)));
        }
        #endregion

        #region Equality
        /// <summary>
        /// Determines if two altitudes are equal
        /// </summary>
        /// <param name="left">The first altitude to compare</param>
        /// <param name="right">The second altitude to compare</param>
        /// <returns>true if left equals right; otherwise, false</returns>
        public static bool operator ==(Altitude left, Altitude right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Determines if two altitudes are not equal
        /// </summary>
        /// <param name="left">The first altitude to compare</param>
        /// <param name="right">The second altitude to compare</param>
        /// <returns>true if left does not equals right; otherwise, false</returns>
        public static bool operator !=(Altitude left, Altitude right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Returns a value indicating whether this instance and a specified System.Object represent the same type and value.
        /// </summary>
        /// <param name="obj">The object to compare with this instance.</param>
        /// <returns>true if value is a altitude and equal to this instance; otherwise, false.</returns>
        public override bool Equals(object obj)
        {
            if (obj is Altitude)
                return Equals((Altitude)obj);
            else
                return false;
        }

        /// <summary>
        /// Returns the hash code of the altitude in metres
        /// </summary>
        /// <returns>A 32-bit signed integer hash code.</returns>
        public override int GetHashCode()
        {
            return _altitude.GetHashCode();
        }

        #region IEquatable<altitude>
        /// <summary>
        /// Returns a value indicating whether this instance and a specified altitude represent the same value.
        /// </summary>
        /// <param name="other">The altitude to compare with this instance.</param>
        /// <returns>true if value equal to this instance; otherwise, false.</returns>
        public bool Equals(Altitude other)
        {
            return _altitude == other._altitude;
        }

        #endregion
        #endregion

        #region Comparison
        /// <summary>
        /// Returns a value indicating whether a specified altitude is less than another specified altitude.
        /// </summary>
        /// <param name="left">The first altitude to compare</param>
        /// <param name="right">The second altitude to compare</param>
        /// <returns>true if left is less than right; otherwise, false.</returns>
        public static bool operator <(Altitude left, Altitude right)
        {
            return left._altitude < right._altitude;
        }

        /// <summary>
        /// Returns a value indicating whether a specified altitude is less than or equal to another specified altitude.
        /// </summary>
        /// <param name="left">The first altitude to compare</param>
        /// <param name="right">The second altitude to compare</param>
        /// <returns>true if left is less than or equal to right; otherwise, false.</returns>
        public static bool operator <=(Altitude left, Altitude right)
        {
            return left._altitude <= right._altitude;
        }

        /// <summary>
        /// Returns a value indicating whether a specified altitude is greater than another specified altitude.
        /// </summary>
        /// <param name="left">The first altitude to compare</param>
        /// <param name="right">The second altitude to compare</param>
        /// <returns>true if left is greater than right; otherwise, false.</returns>
        public static bool operator >(Altitude left, Altitude right)
        {
            return left._altitude > right._altitude;
        }

        /// <summary>
        /// Returns a value indicating whether a specified altitude is greater than or equal to another specified altitude.
        /// </summary>
        /// <param name="left">The first altitude to compare</param>
        /// <param name="right">The second altitude to compare</param>
        /// <returns>true if left is greater than or equal to right; otherwise, false.</returns>
        public static bool operator >=(Altitude left, Altitude right)
        {
            return left._altitude >= right._altitude;
        }

        #region IComparable<altitude>
        /// <summary>
        /// Compares this instance to a specified altitude object.
        /// </summary>
        /// <param name="other">The object to compare with this instance.</param>
        /// <returns>A signed number indicating the relative values of this instance and value.Return Value Meaning Less than zero This instance is less than value. Zero This instance is equal to value. Greater than zero This instance is greater than value.</returns>
        public int CompareTo(Altitude other)
        {
            return _altitude.CompareTo(other._altitude);
        }
        #endregion

        #region IComparable
        /// <summary>
        /// Compares this instance to a specified System.Object.
        /// </summary>
        /// <param name="obj">The object to compare with this instance, or null.</param>
        /// <returns>A signed number indicating the relative values of this instance and value.Return Value Meaning Less than zero This instance is less than value. Zero This instance is equal to value. Greater than zero This instance is greater than value.-or- value is null.</returns>
        /// <exception cref="ArgumentException">value is not a altitude</exception>
        public int CompareTo(object obj)
        {
            if (obj == null)
                throw new ArgumentNullException("obj");
            if (!(obj is Altitude))
                throw new ArgumentNullException("Expected altitude instance", "obj");
            return CompareTo((Altitude)obj);
        }
        #endregion
        #endregion
    }
}
