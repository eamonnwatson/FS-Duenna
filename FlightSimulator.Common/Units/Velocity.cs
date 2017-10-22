using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Units
{
    public struct Velocity : IComparable, IComparable<Velocity>, IEquatable<Velocity>
    {
        //holds the actual altitude in knots.
        private readonly double _speed;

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
        public double TotalMACH { get { return _speed / KNOTS_PER_MACH; } }

        /// <summary>
        /// Returns the speed in Feet per Minute (used in Vertical Speed)
        /// </summary>
        public double TotalFPM { get { return _speed / KNOTS_PER_FPM; } }

        /// <summary>
        /// Returns the speed in Metres per Second
        /// </summary>
        public double TotalMetresPS { get { return _speed / KNOTS_PER_METRESPS; } }

        /// <summary>
        /// Returns the speed in Knots
        /// </summary>
        public double TotalKnots { get { return _speed; } }

        /// <summary>
        /// Returns the speed in Miles per hour
        /// </summary>
        public double TotalMPH { get { return _speed / KNOTS_PER_MPH; } }

        /// <summary>
        /// Returns the speed in feet per second
        /// </summary>
        public double TotalFPS { get { return _speed / KNOTS_PER_FPS; } }

        /// <summary>
        /// Returns the speed in Kilometers per hour
        /// </summary>
        public double TotalKPH { get { return _speed / KNOTS_PER_KPH; } }
        #endregion

        #region CONSTRUCTOR
        /// <summary>
        /// Initializes a new Velocity value
        /// </summary>
        /// <param name="knots">Initial Velocity in Knots</param>
        public Velocity(double knots)
        {
            _speed = knots;
        }
        #endregion

        public override string ToString()
        {
            return string.Format($"{_speed} Knots", _speed);
        }

        #region STATIC OPERATIONS
        /// <summary>
        /// Create a Velocity using an implicit operator
        /// </summary>
        /// <param name="d">Inital value in metres</param>
        public static implicit operator Velocity(double d)
        {
            return new Velocity(d);
        }

        public static Velocity FromMPH(double mph)
        {
            return new Velocity(mph * KNOTS_PER_MPH);
        }

        public static Velocity FromFPS(double fps)
        {
            return new Velocity(fps * KNOTS_PER_FPS);
        }

        public static Velocity FromFPM(double fpm)
        {
            return new Velocity(fpm * KNOTS_PER_FPM);
        }

        public static Velocity FromMetresPS(double metresPS)
        {
            return new Velocity(metresPS * KNOTS_PER_METRESPS);
        }

        public static Velocity FromKPH(double kph)
        {
            return new Velocity(kph * KNOTS_PER_KPH);
        }

        public static Velocity FormKnots(double knots)
        {
            return new Velocity(knots);
        }

        public static Velocity FromMach(double mach)
        {
            return new Velocity(mach * KNOTS_PER_MACH);
        }
        #endregion

        #region Equality
        /// <summary>
        /// Determines if two velocitys are equal
        /// </summary>
        /// <param name="left">The first velocity to compare</param>
        /// <param name="right">The second velocity to compare</param>
        /// <returns>true if left equals right; otherwise, false</returns>
        public static bool operator ==(Velocity left, Velocity right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Determines if two velocitys are not equal
        /// </summary>
        /// <param name="left">The first velocity to compare</param>
        /// <param name="right">The second velocity to compare</param>
        /// <returns>true if left does not equals right; otherwise, false</returns>
        public static bool operator !=(Velocity left, Velocity right)
        {
            return !left.Equals(right);
        }

        /// <summary>
        /// Returns a value indicating whether this instance and a specified System.Object represent the same type and value.
        /// </summary>
        /// <param name="obj">The object to compare with this instance.</param>
        /// <returns>true if value is a velocity and equal to this instance; otherwise, false.</returns>
        public override bool Equals(object obj)
        {
            if (obj is Velocity)
                return Equals((Velocity)obj);
            else
                return false;
        }

        /// <summary>
        /// Returns the hash code of the velocity in metres
        /// </summary>
        /// <returns>A 32-bit signed integer hash code.</returns>
        public override int GetHashCode()
        {
            return _speed.GetHashCode();
        }

        #region IEquatable<velocity>
        /// <summary>
        /// Returns a value indicating whether this instance and a specified velocity represent the same value.
        /// </summary>
        /// <param name="other">The velocity to compare with this instance.</param>
        /// <returns>true if value equal to this instance; otherwise, false.</returns>
        public bool Equals(Velocity other)
        {
            return _speed == other._speed;
        }

        #endregion
        #endregion

        #region Comparison
        /// <summary>
        /// Returns a value indicating whether a specified velocity is less than another specified velocity.
        /// </summary>
        /// <param name="left">The first velocity to compare</param>
        /// <param name="right">The second velocity to compare</param>
        /// <returns>true if left is less than right; otherwise, false.</returns>
        public static bool operator <(Velocity left, Velocity right)
        {
            return left._speed < right._speed;
        }

        /// <summary>
        /// Returns a value indicating whether a specified velocity is less than or equal to another specified velocity.
        /// </summary>
        /// <param name="left">The first velocity to compare</param>
        /// <param name="right">The second velocity to compare</param>
        /// <returns>true if left is less than or equal to right; otherwise, false.</returns>
        public static bool operator <=(Velocity left, Velocity right)
        {
            return left._speed <= right._speed;
        }

        /// <summary>
        /// Returns a value indicating whether a specified velocity is greater than another specified velocity.
        /// </summary>
        /// <param name="left">The first velocity to compare</param>
        /// <param name="right">The second velocity to compare</param>
        /// <returns>true if left is greater than right; otherwise, false.</returns>
        public static bool operator >(Velocity left, Velocity right)
        {
            return left._speed > right._speed;
        }

        /// <summary>
        /// Returns a value indicating whether a specified velocity is greater than or equal to another specified velocity.
        /// </summary>
        /// <param name="left">The first velocity to compare</param>
        /// <param name="right">The second velocity to compare</param>
        /// <returns>true if left is greater than or equal to right; otherwise, false.</returns>
        public static bool operator >=(Velocity left, Velocity right)
        {
            return left._speed >= right._speed;
        }

        #region IComparable<velocity>
        /// <summary>
        /// Compares this instance to a specified velocity object.
        /// </summary>
        /// <param name="other">The object to compare with this instance.</param>
        /// <returns>A signed number indicating the relative values of this instance and value.Return Value Meaning Less than zero This instance is less than value. Zero This instance is equal to value. Greater than zero This instance is greater than value.</returns>
        public int CompareTo(Velocity other)
        {
            return _speed.CompareTo(other._speed);
        }
        #endregion

        #region IComparable
        /// <summary>
        /// Compares this instance to a specified System.Object.
        /// </summary>
        /// <param name="obj">The object to compare with this instance, or null.</param>
        /// <returns>A signed number indicating the relative values of this instance and value.Return Value Meaning Less than zero This instance is less than value. Zero This instance is equal to value. Greater than zero This instance is greater than value.-or- value is null.</returns>
        /// <exception cref="ArgumentException">value is not a velocity</exception>
        public int CompareTo(object obj)
        {
            if (obj == null)
                throw new ArgumentNullException("obj");
            if (!(obj is Velocity))
                throw new ArgumentNullException("Expected velocity instance", "obj");
            return CompareTo((Velocity)obj);
        }
        #endregion
        #endregion

    }
}
