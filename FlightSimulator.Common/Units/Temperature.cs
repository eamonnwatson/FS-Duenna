using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Units
{
    public struct Temperature : IComparable, IComparable<Temperature>, IEquatable<Temperature>
    {
        // holds the actual temperature in centigrade.
        private readonly double _temperature;

        #region PARAMETERS
        /// <summary>
        /// Returns the temperature in Centigrade
        /// </summary>
        public double Centigrade { get { return _temperature; } }

        /// <summary>
        /// Returns the temperature in Fahrenheit
        /// </summary>
        public double Fahrenheit { get { return _temperature * 9 / 5 + 32; } }

        /// <summary>
        /// Returns the temperature in Kelvin
        /// </summary>
        public double Kelvin { get { return _temperature + 273.15; } }
        #endregion

        #region CONSTRUCTOR
        /// <summary>
        /// Initializes a new Temperature value
        /// </summary>
        /// <param name="temp">Initial Temperature in Centigrade</param>
        public Temperature(double temp)
        {
            if (temp < -273.15) throw new ArgumentOutOfRangeException(String.Format("{0} is less than absolute zero.", temp));
            _temperature = temp;
        }
        #endregion

        public override string ToString()
        {
            return string.Format($"{_temperature} Centigrade", _temperature);
        }

        #region STATIC OPERATIONS
        /// <summary>
        /// Create a Temperature using an implicit operator
        /// </summary>
        /// <param name="d">Inital value in degrees Centigrade</param>
        public static implicit operator Temperature(double d)
        {
            return new Temperature(d);
        }

        /// <summary>
        /// Returns a temperature given an input of Centigrade
        /// </summary>
        /// <param name="centigrade">Temperature given in Centigrade</param>
        /// <returns>Temperature value</returns>
        public static Temperature FromCentigrade(double centigrade)
        {
            return new Temperature(centigrade);
        }

        /// <summary>
        /// Returns a temperature given an input of Fahrenheit
        /// </summary>
        /// <param name="fahrenheit">Temperature given in Fahrenheit</param>
        /// <returns>Temperature value</returns>
        public static Temperature FromFahrenheit(double fahrenheit)
        {
            return new Temperature((fahrenheit - 32) * 5 / 9);
        }

        /// <summary>
        /// Returns a temperature given an input of Kelvin
        /// </summary>
        /// <param name="kelvin">Temperature given in Kelvin</param>
        /// <returns>Temperature value</returns>
        public static Temperature FromKelvin(double kelvin)
        {
            return new Temperature(kelvin - 273.15);
        }

        #endregion

        #region Equality
        /// <summary>
        /// Determines if two temperatures are equal
        /// </summary>
        /// <param name="left">The first temperature to compare</param>
        /// <param name="right">The second temperature to compare</param>
        /// <returns>true if left equals right; otherwise, false</returns>
        public static bool operator ==(Temperature left, Temperature right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Determines if two temperatures are not equal
        /// </summary>
        /// <param name="left">The first temperature to compare</param>
        /// <param name="right">The second temperature to compare</param>
        /// <returns>true if left does not equals right; otherwise, false</returns>
        public static bool operator !=(Temperature left, Temperature right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Returns a value indicating whether this instance and a specified System.Object represent the same type and value.
        /// </summary>
        /// <param name="obj">The object to compare with this instance.</param>
        /// <returns>true if value is a temperature and equal to this instance; otherwise, false.</returns>
        public override bool Equals(object obj)
        {
            if (obj is Temperature)
                return Equals((Temperature)obj);
            else
                return false;
        }

        /// <summary>
        /// Returns the hash code of the temperature in metres
        /// </summary>
        /// <returns>A 32-bit signed integer hash code.</returns>
        public override int GetHashCode()
        {
            return _temperature.GetHashCode();
        }

        #region IEquatable<temperature>
        /// <summary>
        /// Returns a value indicating whether this instance and a specified temperature represent the same value.
        /// </summary>
        /// <param name="other">The temperature to compare with this instance.</param>
        /// <returns>true if value equal to this instance; otherwise, false.</returns>
        public bool Equals(Temperature other)
        {
            return _temperature == other._temperature;
        }

        #endregion
        #endregion

        #region Comparison
        /// <summary>
        /// Returns a value indicating whether a specified temperature is less than another specified temperature.
        /// </summary>
        /// <param name="left">The first temperature to compare</param>
        /// <param name="right">The second temperature to compare</param>
        /// <returns>true if left is less than right; otherwise, false.</returns>
        public static bool operator <(Temperature left, Temperature right)
        {
            return left._temperature < right._temperature;
        }

        /// <summary>
        /// Returns a value indicating whether a specified temperature is less than or equal to another specified temperature.
        /// </summary>
        /// <param name="left">The first temperature to compare</param>
        /// <param name="right">The second temperature to compare</param>
        /// <returns>true if left is less than or equal to right; otherwise, false.</returns>
        public static bool operator <=(Temperature left, Temperature right)
        {
            return left._temperature <= right._temperature;
        }

        /// <summary>
        /// Returns a value indicating whether a specified temperature is greater than another specified temperature.
        /// </summary>
        /// <param name="left">The first temperature to compare</param>
        /// <param name="right">The second temperature to compare</param>
        /// <returns>true if left is greater than right; otherwise, false.</returns>
        public static bool operator >(Temperature left, Temperature right)
        {
            return left._temperature > right._temperature;
        }

        /// <summary>
        /// Returns a value indicating whether a specified temperature is greater than or equal to another specified temperature.
        /// </summary>
        /// <param name="left">The first temperature to compare</param>
        /// <param name="right">The second temperature to compare</param>
        /// <returns>true if left is greater than or equal to right; otherwise, false.</returns>
        public static bool operator >=(Temperature left, Temperature right)
        {
            return left._temperature >= right._temperature;
        }

        #region IComparable<temperature>
        /// <summary>
        /// Compares this instance to a specified temperature object.
        /// </summary>
        /// <param name="other">The object to compare with this instance.</param>
        /// <returns>A signed number indicating the relative values of this instance and value.Return Value Meaning Less than zero This instance is less than value. Zero This instance is equal to value. Greater than zero This instance is greater than value.</returns>
        public int CompareTo(Temperature other)
        {
            return _temperature.CompareTo(other._temperature);
        }
        #endregion

        #region IComparable
        /// <summary>
        /// Compares this instance to a specified System.Object.
        /// </summary>
        /// <param name="obj">The object to compare with this instance, or null.</param>
        /// <returns>A signed number indicating the relative values of this instance and value.Return Value Meaning Less than zero This instance is less than value. Zero This instance is equal to value. Greater than zero This instance is greater than value.-or- value is null.</returns>
        /// <exception cref="ArgumentException">value is not a temperature</exception>
        public int CompareTo(object obj)
        {
            if (obj == null)
                throw new ArgumentNullException("obj");
            if (!(obj is Temperature))
                throw new ArgumentNullException("Expected temperature instance", "obj");
            return CompareTo((Temperature)obj);
        }
        #endregion
        #endregion


    }
}
