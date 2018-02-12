using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Units
{

    public struct Pressure : IEquatable<Pressure>
    {
        // holds the actual pressure in pascals.
        private readonly double pascals;

        private const double PASCALS_PER_HECTOPASCAL = 100;
        private const double PASCALS_PER_PSI = 6894.76;
        private const double PASCALS_PER_INHG = 3386.39;
        private const double PASCALS_PER_BAR = 100000;
        private const double PASCALS_PER_ATMOSPHERE = 101325;

        #region PARAMETERS
        /// <summary>
        /// Returns the pressure in Hectopascals
        /// </summary>
        public double TotalHectopascals => pascals / PASCALS_PER_HECTOPASCAL;

        /// <summary>
        /// Returns the pressure in Pascals
        /// </summary>
        public double TotalPascals => pascals; 

        /// <summary>
        /// Returns the pressure in Pounds per Square Inch
        /// </summary>
        public double TotalPSI => pascals / PASCALS_PER_PSI;

        /// <summary>
        /// Returns the pressure in Inches of Mercury
        /// </summary>
        public double TotalinHG => pascals / PASCALS_PER_INHG;

        /// <summary>
        /// Returns the pressure in Bar
        /// </summary>
        public double TotalBar => pascals / PASCALS_PER_BAR;

        /// <summary>
        /// Returns the pressure in Atmospheres
        /// </summary>
        public double TotalAtmosphere => pascals / PASCALS_PER_ATMOSPHERE;
        #endregion

        #region CONSTRUCTOR
        /// <summary>
        /// Initializes a new Pressure value
        /// </summary>
        /// <param name="pa">Initial Pressure in Pascals</param>
        public Pressure(double pa)
        {
            pascals = pa;
        }
        #endregion

        public override string ToString() =>
            string.Format($"{pascals} Pascals", pascals);

        #region STATIC OPERATIONS
        /// <summary>
        /// Create a Distance using an implicit operator
        /// </summary>
        /// <param name="pascals">Inital value in pascals</param>
        public static implicit operator Pressure(double pascals) =>
            new Pressure(pascals);

        /// <summary>
        /// Returns a pressure given an input of Hectopascals
        /// </summary>
        /// <param name="hPA">Pressure given in Hectopascals</param>
        /// <returns>Pressure value</returns>
        public static Pressure FromHectopascals(double hPA) =>
            new Pressure(hPA * PASCALS_PER_HECTOPASCAL);
        
        /// <summary>
        /// Returns a pressure given an input of Pascals
        /// </summary>
        /// <param name="pascal">Pressure given in Pascals</param>
        /// <returns>Pressure value</returns>
        public static Pressure FromPascals(double pascal) =>
            new Pressure(pascal);

        /// <summary>
        /// Returns a pressure given an input of PSI
        /// </summary>
        /// <param name="psi">Pressure given in Pounds per Square Inch</param>
        /// <returns>Pressure value</returns>
        public static Pressure FromPSI(double psi) =>
            new Pressure(psi * PASCALS_PER_PSI);

        /// <summary>
        /// Returns a pressure given an input of Inches of Mercury
        /// </summary>
        /// <param name="inHG">Pressure given in Inches of Mercury</param>
        /// <returns>Pressure value</returns>
        public static Pressure FrominHG(double inHG) =>
            new Pressure(inHG * PASCALS_PER_INHG);

        /// <summary>
        /// Returns a pressure given an input of Bar
        /// </summary>
        /// <param name="bar">Pressure given in Bar</param>
        /// <returns>Pressure value</returns>
        public static Pressure FromBar(double bar) =>
            new Pressure(bar * PASCALS_PER_BAR);

        /// <summary>
        /// Returns a pressure given an input of Atmostphere
        /// </summary>
        /// <param name="atmosphere">Pressure given in Atmostphere</param>
        /// <returns>Pressure value</returns>
        public static Pressure FromAtmosphere(double atmosphere) =>
            new Pressure(atmosphere * PASCALS_PER_ATMOSPHERE);
        #endregion

        #region Equality
        /// <summary>
        /// Determines if two pressures are equal
        /// </summary>
        /// <param name="left">The first pressure to compare</param>
        /// <param name="right">The second pressure to compare</param>
        /// <returns>true if left equals right; otherwise, false</returns>
        public static bool operator ==(Pressure left, Pressure right) =>
            (ReferenceEquals(left, null) && ReferenceEquals(right, null)) ||
            (!ReferenceEquals(left, null) && left.Equals(right));

        /// <summary>
        /// Determines if two pressures are not equal
        /// </summary>
        /// <param name="left">The first pressure to compare</param>
        /// <param name="right">The second pressure to compare</param>
        /// <returns>true if left does not equals right; otherwise, false</returns>
        public static bool operator !=(Pressure left, Pressure right) =>
            !(left == right);

        /// <summary>
        /// Returns a value indicating whether this instance and a specified System.Object represent the same type and value.
        /// </summary>
        /// <param name="obj">The object to compare with this instance.</param>
        /// <returns>true if value is a pressure and equal to this instance; otherwise, false.</returns>
        public override bool Equals(object obj) =>
            obj is Pressure && Equals((Pressure)obj);

        /// <summary>
        /// Returns the hash code of the pressure in metres
        /// </summary>
        /// <returns>A 32-bit signed integer hash code.</returns>
        public override int GetHashCode() =>
            pascals.GetHashCode();

        #region IEquatable<pressure>
        /// <summary>
        /// Returns a value indicating whether this instance and a specified pressure represent the same value.
        /// </summary>
        /// <param name="other">The pressure to compare with this instance.</param>
        /// <returns>true if value equal to this instance; otherwise, false.</returns>
        public bool Equals(Pressure other) =>
            other != null && pascals == other.pascals;

        #endregion
        #endregion

    }
}
