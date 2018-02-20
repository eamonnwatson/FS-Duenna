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

    public struct Altitude : IEquatable<Altitude>
    {
        // conversion constants
        private const double FEET_PER_METRE = 3.2808399;

        // holds the actual altitude in feet.
        private readonly double feet;

        /// <summary>
        /// Returns the altitude in Feet
        /// </summary>
        public double TotalFeet 
            => feet;

        /// <summary>
        /// Returns the altitude in Metres
        /// </summary>
        public double TotalMetres 
            => feet / FEET_PER_METRE;

        /// <summary>
        /// Initializes a new Altitude value
        /// </summary>
        /// <param name="feet">Initial Altitude in Feet</param>
        public Altitude(double feet)
            => this.feet = feet;

        /// <summary>
        /// Outputs the Altitude as the raw altitude in feet
        /// </summary>
        /// <returns>Current Altitude value in feet</returns>
        public override string ToString() 
            => $"{feet:N1} ft";

        /// <summary>
        /// Create a Distance using an implicit operator
        /// </summary>
        /// <param name="feet">Inital value in metres</param>
        public static implicit operator Altitude(double feet) 
            => new Altitude(feet);


        /// <summary>
        /// Returns a altitude given an input of Feet
        /// </summary>
        /// <param name="feet">Altitude given in Feet</param>
        /// <returns>Altitude value</returns>
        public static Altitude FromFeet(double feet) 
            =>  new Altitude(feet);

        /// <summary>
        /// Returns a altitude given an input of Metres
        /// </summary>
        /// <param name="metres">Altitude given in Metres</param>
        /// <returns>Altitude value</returns>
        public static Altitude FromMetres(double metres) 
            => new Altitude(metres * FEET_PER_METRE);

        /// <summary>
        /// Calculates a pressure altitude
        /// </summary>
        /// <param name="altitude">Altitude value used in the calculation however must be TRUE altitude</param>
        /// <param name="pressure">Current pressure</param>
        /// <returns>Returns the pressure altitude </returns>
        public static Altitude GetPressureAltitude(Altitude altitude, Pressure pressure) 
            => new Altitude(((29.92 - pressure.TotalinHG) * 1000) + altitude.TotalFeet);

        /// <summary>
        /// Calculates a density altitude
        /// </summary>
        /// <param name="altitude">Altitude value used in the calculation however must be TRUE altitude</param>
        /// <param name="pressure">Current pressure</param>
        /// <param name="temperature">Current Temperature</param>
        /// <returns>Returns the Density altitude </returns>
        public static Altitude GetDensityAltitude(Altitude altitude, Pressure pressure, Temperature temperature)
        {
            var pressureAlt = GetPressureAltitude(altitude, pressure);
            return new Altitude(pressureAlt.TotalFeet + 118.8 * (temperature.Centigrade - (15 - 1.98 / 1000 * pressureAlt.TotalFeet)));
        }

        /// <summary>
        /// Subtracts one altitude from another
        /// </summary>
        /// <param name="left">1st Altitude parameter</param>
        /// <param name="right">2ne Altitude parameter</param>
        /// <returns>new altitude with the result of the subtraction</returns>
        public static Altitude operator -(Altitude left, Altitude right)
            => new Altitude(left.feet - right.feet);

        /// <summary>
        /// Adds one altitude to another
        /// </summary>
        /// <param name="left">1st Altitude parameter</param>
        /// <param name="right">2ne Altitude parameter</param>
        /// <returns>new altitude with the result of the Addition</returns>
        public static Altitude operator +(Altitude left, Altitude right)
            => new Altitude(left.feet + right.feet);

        /// <summary>
        /// Determines if two altitudes are equal
        /// </summary>
        /// <param name="left">The first altitude to compare</param>
        /// <param name="right">The second altitude to compare</param>
        /// <returns>true if left equals right; otherwise, false</returns>
        public static bool operator ==(Altitude left, Altitude right) 
            => (ReferenceEquals(left, null) && ReferenceEquals(right, null)) || 
            (!ReferenceEquals(left, null) && left.Equals(right));

        /// <summary>
        /// Determines if two altitudes are not equal
        /// </summary>
        /// <param name="left">The first altitude to compare</param>
        /// <param name="right">The second altitude to compare</param>
        /// <returns>true if left does not equals right; otherwise, false</returns>
        public static bool operator !=(Altitude left, Altitude right) 
            =>  !(left == right);

        /// <summary>
        /// Returns a value indicating whether this instance and a specified System.Object represent the same type and value.
        /// </summary>
        /// <param name="obj">The object to compare with this instance.</param>
        /// <returns>true if value is a altitude and equal to this instance; otherwise, false.</returns>
        public override bool Equals(object obj) 
            => obj is Altitude && Equals((Altitude)obj);

        /// <summary>
        /// Returns the hash code of the altitude in metres
        /// </summary>
        /// <returns>A 32-bit signed integer hash code.</returns>
        public override int GetHashCode() 
            => feet.GetHashCode();

        /// <summary>
        /// Returns a value indicating whether this instance and a specified altitude represent the same value.
        /// </summary>
        /// <param name="other">The altitude to compare with this instance.</param>
        /// <returns>true if value equal to this instance; otherwise, false.</returns>
        public bool Equals(Altitude other) 
            => other != null && feet == other.feet;


    }
}
