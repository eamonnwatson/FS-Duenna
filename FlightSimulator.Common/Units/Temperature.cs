using System;

namespace EW.FlightSimulator.Common.Units
{

    public struct Temperature : IEquatable<Temperature>
    {
        // holds the actual temperature in centigrade.
        private readonly double centigrade;

        #region PARAMETERS
        /// <summary>
        /// Returns the temperature in Centigrade
        /// </summary>
        public double Centigrade => centigrade;

        /// <summary>
        /// Returns the temperature in Fahrenheit
        /// </summary>
        public double Fahrenheit => centigrade * 9 / 5 + 32;

        /// <summary>
        /// Returns the temperature in Kelvin
        /// </summary>
        public double Kelvin => centigrade + 273.15;
        #endregion

        #region CONSTRUCTOR
        /// <summary>
        /// Initializes a new Temperature value
        /// </summary>
        /// <param name="temp">Initial Temperature in Centigrade</param>
        public Temperature(double temp)
        {
            if (temp < -273.15) throw new ArgumentOutOfRangeException(String.Format("{0} is less than absolute zero.", temp));
            centigrade = temp;
        }
        #endregion

        public override string ToString() =>
            string.Format($"{centigrade} Centigrade", centigrade);

        #region STATIC OPERATIONS
        /// <summary>
        /// Create a Temperature using an implicit operator
        /// </summary>
        /// <param name="centigrade">Inital value in degrees Centigrade</param>
        public static implicit operator Temperature(double centigrade) =>
            new Temperature(centigrade);
        

        /// <summary>
        /// Returns a temperature given an input of Centigrade
        /// </summary>
        /// <param name="centigrade">Temperature given in Centigrade</param>
        /// <returns>Temperature value</returns>
        public static Temperature FromCentigrade(double centigrade) =>
            new Temperature(centigrade);

        /// <summary>
        /// Returns a temperature given an input of Fahrenheit
        /// </summary>
        /// <param name="fahrenheit">Temperature given in Fahrenheit</param>
        /// <returns>Temperature value</returns>
        public static Temperature FromFahrenheit(double fahrenheit) =>
            new Temperature((fahrenheit - 32) * 5 / 9);

        /// <summary>
        /// Returns a temperature given an input of Kelvin
        /// </summary>
        /// <param name="kelvin">Temperature given in Kelvin</param>
        /// <returns>Temperature value</returns>
        public static Temperature FromKelvin(double kelvin) =>
            new Temperature(kelvin - 273.15);

        #endregion

        #region Equality
        /// <summary>
        /// Determines if two temperatures are equal
        /// </summary>
        /// <param name="left">The first temperature to compare</param>
        /// <param name="right">The second temperature to compare</param>
        /// <returns>true if left equals right; otherwise, false</returns>
        public static bool operator ==(Temperature left, Temperature right) =>
            (ReferenceEquals(left, null) && ReferenceEquals(right, null)) ||
            (!ReferenceEquals(left, null) && left.Equals(right));

        /// <summary>
        /// Determines if two temperatures are not equal
        /// </summary>
        /// <param name="left">The first temperature to compare</param>
        /// <param name="right">The second temperature to compare</param>
        /// <returns>true if left does not equals right; otherwise, false</returns>
        public static bool operator !=(Temperature left, Temperature right) =>
            !(left == right);

        /// <summary>
        /// Returns a value indicating whether this instance and a specified System.Object represent the same type and value.
        /// </summary>
        /// <param name="obj">The object to compare with this instance.</param>
        /// <returns>true if value is a temperature and equal to this instance; otherwise, false.</returns>
        public override bool Equals(object obj) =>
            obj is Temperature && Equals((Temperature)obj);

        /// <summary>
        /// Returns the hash code of the temperature in metres
        /// </summary>
        /// <returns>A 32-bit signed integer hash code.</returns>
        public override int GetHashCode() =>
            centigrade.GetHashCode();

        #region IEquatable<temperature>
        /// <summary>
        /// Returns a value indicating whether this instance and a specified temperature represent the same value.
        /// </summary>
        /// <param name="other">The temperature to compare with this instance.</param>
        /// <returns>true if value equal to this instance; otherwise, false.</returns>
        public bool Equals(Temperature other) =>
            other != null && centigrade == other.centigrade;

        #endregion
        #endregion

    }
}
