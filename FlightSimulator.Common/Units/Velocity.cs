using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Units
{

    public struct Velocity : IEquatable<Velocity>
    {
        //holds the actual altitude in knots.
        private readonly double knots;

        private const double KNOTS_PER_MACH = 666.739;
        private const double KNOTS_PER_METRESPS = 1.94384;
        private const double KNOTS_PER_MPH = 0.868976;
        private const double KNOTS_PER_FPS = 0.592484;
        private const double KNOTS_PER_KPH = 0.539957;
        private const double KNOTS_PER_FPM = 0.00987473;

        #region PARAMETERS
        /// <summary>
        /// Returns the speed as a measure of Mach Number
        /// </summary>
        public double TotalMACH => knots / KNOTS_PER_MACH;

        /// <summary>
        /// Returns the speed in Feet per Minute (used in Vertical Speed)
        /// </summary>
        public double TotalFPM => knots / KNOTS_PER_FPM;

        /// <summary>
        /// Returns the speed in Metres per Second
        /// </summary>
        public double TotalMetresPS => knots / KNOTS_PER_METRESPS; 

        /// <summary>
        /// Returns the speed in Knots
        /// </summary>
        public double TotalKnots => knots;

        /// <summary>
        /// Returns the speed in Miles per hour
        /// </summary>
        public double TotalMPH => knots / KNOTS_PER_MPH; 

        /// <summary>
        /// Returns the speed in feet per second
        /// </summary>
        public double TotalFPS => knots / KNOTS_PER_FPS; 

        /// <summary>
        /// Returns the speed in Kilometers per hour
        /// </summary>
        public double TotalKPH => knots / KNOTS_PER_KPH; 
        #endregion

        #region CONSTRUCTOR
        /// <summary>
        /// Initializes a new Velocity value
        /// </summary>
        /// <param name="knots">Initial Velocity in Knots</param>
        public Velocity(double knots)
        {
            this.knots = knots;
        }
        #endregion

        public override string ToString() => $"{knots:F1} kts";

        #region STATIC OPERATIONS
        /// <summary>
        /// Create a Velocity using an implicit operator
        /// </summary>
        /// <param name="knots">Inital value in knots</param>
        public static implicit operator Velocity(double knots) 
            => new Velocity(knots);

        public static Velocity FromMPH(double mph) 
            => new Velocity(mph * KNOTS_PER_MPH);

        public static Velocity FromFPS(double fps) 
            => new Velocity(fps * KNOTS_PER_FPS);

        public static Velocity FromFPM(double fpm) 
            => new Velocity(fpm * KNOTS_PER_FPM);

        public static Velocity FromMetresPS(double metresPS) 
            => new Velocity(metresPS * KNOTS_PER_METRESPS);

        public static Velocity FromKPH(double kph) 
            => new Velocity(kph * KNOTS_PER_KPH);

        public static Velocity FormKnots(double knots) 
            => new Velocity(knots);

        public static Velocity FromMach(double mach) 
            => new Velocity(mach * KNOTS_PER_MACH);
        
        #endregion

        public static Velocity operator -(Velocity left, Velocity right)
            => new Velocity(left.knots - right.knots);


        #region Equality
        /// <summary>
        /// Determines if two velocitys are equal
        /// </summary>
        /// <param name="left">The first velocity to compare</param>
        /// <param name="right">The second velocity to compare</param>
        /// <returns>true if left equals right; otherwise, false</returns>
        public static bool operator ==(Velocity left, Velocity right) =>
            (ReferenceEquals(left, null) && ReferenceEquals(right, null)) ||
            (!ReferenceEquals(left, null) && left.Equals(right));

        /// <summary>
        /// Determines if two velocitys are not equal
        /// </summary>
        /// <param name="left">The first velocity to compare</param>
        /// <param name="right">The second velocity to compare</param>
        /// <returns>true if left does not equals right; otherwise, false</returns>
        public static bool operator !=(Velocity left, Velocity right) =>
            !(left == right);

        /// <summary>
        /// Returns a value indicating whether this instance and a specified System.Object represent the same type and value.
        /// </summary>
        /// <param name="obj">The object to compare with this instance.</param>
        /// <returns>true if value is a velocity and equal to this instance; otherwise, false.</returns>
        public override bool Equals(object obj) =>
            obj is Velocity && Equals((Velocity)obj);

        /// <summary>
        /// Returns the hash code of the velocity in metres
        /// </summary>
        /// <returns>A 32-bit signed integer hash code.</returns>
        public override int GetHashCode() =>
            knots.GetHashCode();

        #region IEquatable<velocity>
        /// <summary>
        /// Returns a value indicating whether this instance and a specified velocity represent the same value.
        /// </summary>
        /// <param name="other">The velocity to compare with this instance.</param>
        /// <returns>true if value equal to this instance; otherwise, false.</returns>
        public bool Equals(Velocity other) =>
            other != null && knots == other.knots;

        #endregion
        #endregion

    }
}
