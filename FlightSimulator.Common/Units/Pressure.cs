using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Units
{
    public struct Pressure : IComparable, IComparable<Pressure>, IEquatable<Pressure>
    {
        // holds the actual pressure in pascals.
        private readonly double _pressure;

        private const double PASCALS_PER_HECTOPASCAL = 100;
        private const double PASCALS_PER_PSI = 6894.76;
        private const double PASCALS_PER_INHG = 3386.39;
        private const double PASCALS_PER_BAR = 100000;
        private const double PASCALS_PER_ATMOSPHERE = 101325;


        #region PARAMETERS
        /// <summary>
        /// Returns the pressure in Hectopascals
        /// </summary>
        public double TotalHectopascals { get { return _pressure / PASCALS_PER_HECTOPASCAL; } }

        /// <summary>
        /// Returns the pressure in Pascals
        /// </summary>
        public double TotalPascals { get { return _pressure; } }

        /// <summary>
        /// Returns the pressure in Pounds per Square Inch
        /// </summary>
        public double TotalPSI { get { return _pressure / PASCALS_PER_PSI; } }

        /// <summary>
        /// Returns the pressure in Inches of Mercury
        /// </summary>
        public double TotalinHG { get { return _pressure / PASCALS_PER_INHG; } }

        /// <summary>
        /// Returns the pressure in Bar
        /// </summary>
        public double TotalBar { get { return _pressure / PASCALS_PER_BAR; } }

        /// <summary>
        /// Returns the pressure in Atmospheres
        /// </summary>
        public double TotalAtmosphere { get { return _pressure / PASCALS_PER_ATMOSPHERE; } }
        #endregion

        #region CONSTRUCTOR
        /// <summary>
        /// Initializes a new Pressure value
        /// </summary>
        /// <param name="pa">Initial Pressure in Pascals</param>
        public Pressure(double pa)
        {
            _pressure = pa;
        }
        #endregion

        public override string ToString()
        {
            return string.Format($"{_pressure} Pascals", _pressure);
        }

        #region STATIC OPERATIONS
        /// <summary>
        /// Create a Distance using an implicit operator
        /// </summary>
        /// <param name="d">Inital value in metres</param>
        public static implicit operator Pressure(double d)
        {
            return new Pressure(d);
        }

        /// <summary>
        /// Returns a pressure given an input of Hectopascals
        /// </summary>
        /// <param name="hPA">Pressure given in Hectopascals</param>
        /// <returns>Pressure value</returns>
        public static Pressure FromHectopascals(double hPA)
        {
            return new Pressure(hPA * PASCALS_PER_HECTOPASCAL);
        }

        /// <summary>
        /// Returns a pressure given an input of Pascals
        /// </summary>
        /// <param name="pascal">Pressure given in Pascals</param>
        /// <returns>Pressure value</returns>
        public static Pressure FromPascals(double pascal)
        {
            return new Pressure(pascal);
        }

        /// <summary>
        /// Returns a pressure given an input of PSI
        /// </summary>
        /// <param name="psi">Pressure given in Pounds per Square Inch</param>
        /// <returns>Pressure value</returns>
        public static Pressure FromPSI(double psi)
        {
            return new Pressure(psi * PASCALS_PER_PSI);
        }

        /// <summary>
        /// Returns a pressure given an input of Inches of Mercury
        /// </summary>
        /// <param name="inHG">Pressure given in Inches of Mercury</param>
        /// <returns>Pressure value</returns>
        public static Pressure FrominHG(double inHG)
        {
            return new Pressure(inHG * PASCALS_PER_INHG);
        }

        /// <summary>
        /// Returns a pressure given an input of Bar
        /// </summary>
        /// <param name="bar">Pressure given in Bar</param>
        /// <returns>Pressure value</returns>
        public static Pressure FromBar(double bar)
        {
            return new Pressure(bar * PASCALS_PER_BAR);
        }

        /// <summary>
        /// Returns a pressure given an input of Atmostphere
        /// </summary>
        /// <param name="atmosphere">Pressure given in Atmostphere</param>
        /// <returns>Pressure value</returns>
        public static Pressure FromAtmosphere(double atmosphere)
        {
            return new Pressure(atmosphere * PASCALS_PER_ATMOSPHERE);
        }
        #endregion

        #region Equality
        /// <summary>
        /// Determines if two pressures are equal
        /// </summary>
        /// <param name="left">The first pressure to compare</param>
        /// <param name="right">The second pressure to compare</param>
        /// <returns>true if left equals right; otherwise, false</returns>
        public static bool operator ==(Pressure left, Pressure right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Determines if two pressures are not equal
        /// </summary>
        /// <param name="left">The first pressure to compare</param>
        /// <param name="right">The second pressure to compare</param>
        /// <returns>true if left does not equals right; otherwise, false</returns>
        public static bool operator !=(Pressure left, Pressure right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Returns a value indicating whether this instance and a specified System.Object represent the same type and value.
        /// </summary>
        /// <param name="obj">The object to compare with this instance.</param>
        /// <returns>true if value is a pressure and equal to this instance; otherwise, false.</returns>
        public override bool Equals(object obj)
        {
            if (obj is Pressure)
                return Equals((Pressure)obj);
            else
                return false;
        }

        /// <summary>
        /// Returns the hash code of the pressure in metres
        /// </summary>
        /// <returns>A 32-bit signed integer hash code.</returns>
        public override int GetHashCode()
        {
            return _pressure.GetHashCode();
        }

        #region IEquatable<pressure>
        /// <summary>
        /// Returns a value indicating whether this instance and a specified pressure represent the same value.
        /// </summary>
        /// <param name="other">The pressure to compare with this instance.</param>
        /// <returns>true if value equal to this instance; otherwise, false.</returns>
        public bool Equals(Pressure other)
        {
            return _pressure == other._pressure;
        }

        #endregion
        #endregion

        #region Comparison
        /// <summary>
        /// Returns a value indicating whether a specified pressure is less than another specified pressure.
        /// </summary>
        /// <param name="left">The first pressure to compare</param>
        /// <param name="right">The second pressure to compare</param>
        /// <returns>true if left is less than right; otherwise, false.</returns>
        public static bool operator <(Pressure left, Pressure right)
        {
            return left._pressure < right._pressure;
        }

        /// <summary>
        /// Returns a value indicating whether a specified pressure is less than or equal to another specified pressure.
        /// </summary>
        /// <param name="left">The first pressure to compare</param>
        /// <param name="right">The second pressure to compare</param>
        /// <returns>true if left is less than or equal to right; otherwise, false.</returns>
        public static bool operator <=(Pressure left, Pressure right)
        {
            return left._pressure <= right._pressure;
        }

        /// <summary>
        /// Returns a value indicating whether a specified pressure is greater than another specified pressure.
        /// </summary>
        /// <param name="left">The first pressure to compare</param>
        /// <param name="right">The second pressure to compare</param>
        /// <returns>true if left is greater than right; otherwise, false.</returns>
        public static bool operator >(Pressure left, Pressure right)
        {
            return left._pressure > right._pressure;
        }

        /// <summary>
        /// Returns a value indicating whether a specified pressure is greater than or equal to another specified pressure.
        /// </summary>
        /// <param name="left">The first pressure to compare</param>
        /// <param name="right">The second pressure to compare</param>
        /// <returns>true if left is greater than or equal to right; otherwise, false.</returns>
        public static bool operator >=(Pressure left, Pressure right)
        {
            return left._pressure >= right._pressure;
        }

        #region IComparable<pressure>
        /// <summary>
        /// Compares this instance to a specified pressure object.
        /// </summary>
        /// <param name="other">The object to compare with this instance.</param>
        /// <returns>A signed number indicating the relative values of this instance and value.Return Value Meaning Less than zero This instance is less than value. Zero This instance is equal to value. Greater than zero This instance is greater than value.</returns>
        public int CompareTo(Pressure other)
        {
            return _pressure.CompareTo(other._pressure);
        }
        #endregion

        #region IComparable
        /// <summary>
        /// Compares this instance to a specified System.Object.
        /// </summary>
        /// <param name="obj">The object to compare with this instance, or null.</param>
        /// <returns>A signed number indicating the relative values of this instance and value.Return Value Meaning Less than zero This instance is less than value. Zero This instance is equal to value. Greater than zero This instance is greater than value.-or- value is null.</returns>
        /// <exception cref="ArgumentException">value is not a pressure</exception>
        public int CompareTo(object obj)
        {
            if (obj == null)
                throw new ArgumentNullException("obj");
            if (!(obj is Pressure))
                throw new ArgumentNullException("Expected pressure instance", "obj");
            return CompareTo((Pressure)obj);
        }
        #endregion
        #endregion



    }
}
