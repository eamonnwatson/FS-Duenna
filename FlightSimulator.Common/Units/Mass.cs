using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Units
{
    public struct Mass : IComparable, IComparable<Mass>, IEquatable<Mass>
    {
        // holds the actual mass in kilograms.
        private readonly double _mass;

        private const double KILOGRAMS_PER_IMP_TON = 1016.05;
        private const double KILOGRAMS_PER_TONNE = 1000;
        private const double KILOGRAMS_PER_US_TON = 907.185;
        private const double KILOGRAMS_PER_STONE = 6.35029;
        private const double KILOGRAMS_PER_POUND = 0.453592;
        private const double KILOGRAMS_PER_OZ = 0.0283495;
        private const double KILOGRAMS_PER_GRAM = 0.001;

        #region PARAMETERS
        /// <summary>
        /// Returns the mass in Imperial Tonnes (Used in countries such as the UK and Commonwealth of Nations that formerly used, or still use the Imperial system)
        /// This unit is used in aviation fuel measurements.
        /// </summary>
        public double TotalImpTons { get { return _mass / KILOGRAMS_PER_IMP_TON; } }

        /// <summary>
        /// Returns the mass in Metric Tons (1000 kg, used in countries such as UK, Canada, Australia, and other areas that had used the imperial system, the tonne is the form of ton legal in trade.)
        /// </summary>
        public double TotalTonnes { get { return _mass / KILOGRAMS_PER_TONNE; } }

        /// <summary>
        /// Returns the mass in US Tons (Short Ton, used primarily in the United States)
        /// </summary>
        public double TotalUSTons { get { return _mass / KILOGRAMS_PER_US_TON; } }

        /// <summary>
        /// Returns the mass in Stones (14 lbs, it is a unit of mass in the Imperial system of weights and measures used in the United Kingdom, Ireland, and most Commonwealth countries.)
        /// </summary>
        public double TotalStones { get { return _mass / KILOGRAMS_PER_STONE; } }

        /// <summary>
        /// Returns the mass in Kilograms
        /// </summary>
        public double TotalKilograms { get { return _mass; } }

        /// <summary>
        /// Returns the mass in pounds
        /// </summary>
        public double TotalPounds { get { return _mass / KILOGRAMS_PER_POUND; } }

        /// <summary>
        /// returns the mass in ounces
        /// </summary>
        public double TotalOunces { get { return _mass / KILOGRAMS_PER_OZ; } }

        /// <summary>
        /// returns the mass in grams
        /// </summary>
        public double TotalGrams { get { return _mass / KILOGRAMS_PER_GRAM; } }
        #endregion

        #region CONSTRUCTOR
        /// <summary>
        /// Initializes a new Mass value
        /// </summary>
        /// <param name="kilograms">Initial Mass in Kilograms</param>
        public Mass(double kilograms)
        {
            _mass = kilograms;
        }
        #endregion

        public override string ToString()
        {
            return string.Format($"{_mass} Kilograms", _mass);
        }

        #region STATIC OPERATIONS

        /// <summary>
        /// Create a Mass using an implicit operator
        /// </summary>
        /// <param name="d">Inital value in metres</param>
        public static implicit operator Mass(double d)
        {
            return new Mass(d);
        }

        /// <summary>
        /// Returns a mass given an input of Imperial Tons
        /// </summary>
        /// <param name="impTons">Mass given in Imperial Tons</param>
        /// <returns>Mass value</returns>
        public static Mass FromImpTons(double impTons)
        {
            return new Mass(impTons * KILOGRAMS_PER_IMP_TON);
        }

        /// <summary>
        /// Returns a mass given an input of Metric Tons
        /// </summary>
        /// <param name="tonnes">Mass given in Metric Tons</param>
        /// <returns>Mass value</returns>
        public static Mass FromTonnes(double tonnes)
        {
            return new Mass(tonnes * KILOGRAMS_PER_TONNE);
        }

        /// <summary>
        /// Returns a mass given an input of US Tons
        /// </summary>
        /// <param name="usTons">Mass given in US Tons</param>
        /// <returns>Mass value</returns>
        public static Mass FromUSTons(double usTons)
        {
            return new Mass(usTons * KILOGRAMS_PER_US_TON);
        }

        /// <summary>
        /// Returns a mass given an input of Stones
        /// </summary>
        /// <param name="stones">Mass given in Stones</param>
        /// <returns>Mass value</returns>
        public static Mass FromStones(double stones)
        {
            return new Mass(stones * KILOGRAMS_PER_STONE);
        }

        /// <summary>
        /// Returns a mass given an input of Kilograms
        /// </summary>
        /// <param name="kilograms">Mass given in Kilograms</param>
        /// <returns>Mass value</returns>
        public static Mass FromKilograms(double kilograms)
        {
            return new Mass(kilograms);
        }

        /// <summary>
        /// Returns a mass given an input of Pounds
        /// </summary>
        /// <param name="pounds">Mass given in Pounds</param>
        /// <returns>Mass value</returns>
        public static Mass FromPounds(double pounds)
        {
            return new Mass(pounds * KILOGRAMS_PER_POUND);
        }

        /// <summary>
        /// Returns a mass given an input of Ounces
        /// </summary>
        /// <param name="ounces">Mass given in Ounces</param>
        /// <returns>Mass value</returns>
        public static Mass FromOunces(double ounces)
        {
            return new Mass(ounces * KILOGRAMS_PER_OZ);
        }

        /// <summary>
        /// Returns a mass given an input of Grams
        /// </summary>
        /// <param name="grams">Mass given in Grams</param>
        /// <returns>Mass value</returns>
        public static Mass FromGrams(double grams)
        {
            return new Mass(grams * KILOGRAMS_PER_GRAM);
        }

        #endregion


        #region Equality
        /// <summary>
        /// Determines if two altitudes are equal
        /// </summary>
        /// <param name="left">The first altitude to compare</param>
        /// <param name="right">The second altitude to compare</param>
        /// <returns>true if left equals right; otherwise, false</returns>
        public static bool operator ==(Mass left, Mass right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Determines if two altitudes are not equal
        /// </summary>
        /// <param name="left">The first altitude to compare</param>
        /// <param name="right">The second altitude to compare</param>
        /// <returns>true if left does not equals right; otherwise, false</returns>
        public static bool operator !=(Mass left, Mass right)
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
            if (obj is Mass)
                return Equals((Mass)obj);
            else
                return false;
        }

        /// <summary>
        /// Returns the hash code of the altitude in metres
        /// </summary>
        /// <returns>A 32-bit signed integer hash code.</returns>
        public override int GetHashCode()
        {
            return _mass.GetHashCode();
        }

        #region IEquatable<altitude>
        /// <summary>
        /// Returns a value indicating whether this instance and a specified altitude represent the same value.
        /// </summary>
        /// <param name="other">The altitude to compare with this instance.</param>
        /// <returns>true if value equal to this instance; otherwise, false.</returns>
        public bool Equals(Mass other)
        {
            return _mass == other._mass;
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
        public static bool operator <(Mass left, Mass right)
        {
            return left._mass < right._mass;
        }

        /// <summary>
        /// Returns a value indicating whether a specified altitude is less than or equal to another specified altitude.
        /// </summary>
        /// <param name="left">The first altitude to compare</param>
        /// <param name="right">The second altitude to compare</param>
        /// <returns>true if left is less than or equal to right; otherwise, false.</returns>
        public static bool operator <=(Mass left, Mass right)
        {
            return left._mass <= right._mass;
        }

        /// <summary>
        /// Returns a value indicating whether a specified altitude is greater than another specified altitude.
        /// </summary>
        /// <param name="left">The first altitude to compare</param>
        /// <param name="right">The second altitude to compare</param>
        /// <returns>true if left is greater than right; otherwise, false.</returns>
        public static bool operator >(Mass left, Mass right)
        {
            return left._mass > right._mass;
        }

        /// <summary>
        /// Returns a value indicating whether a specified altitude is greater than or equal to another specified altitude.
        /// </summary>
        /// <param name="left">The first altitude to compare</param>
        /// <param name="right">The second altitude to compare</param>
        /// <returns>true if left is greater than or equal to right; otherwise, false.</returns>
        public static bool operator >=(Mass left, Mass right)
        {
            return left._mass >= right._mass;
        }

        #region IComparable<altitude>
        /// <summary>
        /// Compares this instance to a specified altitude object.
        /// </summary>
        /// <param name="other">The object to compare with this instance.</param>
        /// <returns>A signed number indicating the relative values of this instance and value.Return Value Meaning Less than zero This instance is less than value. Zero This instance is equal to value. Greater than zero This instance is greater than value.</returns>
        public int CompareTo(Mass other)
        {
            return _mass.CompareTo(other._mass);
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
            if (!(obj is Mass))
                throw new ArgumentNullException("Expected altitude instance", "obj");
            return CompareTo((Mass)obj);
        }
        #endregion
        #endregion



    }
}
