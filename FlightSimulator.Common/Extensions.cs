using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common
{
    public static class Extensions
    {
        public static string ToLongString(this DateTime dateTime)
            => dateTime.ToString("yyyy-MM-dd HH:mm:ss");

        public static string ToShortString(this DateTime dateTime)
            => dateTime.ToString("yyyy-MM-dd");

        internal static bool IsTrue(this byte value)
        {
            return value == 1 ? true : false;
        }

        internal static bool IsTrue(this short value)
        {
            return value == 1 ? true : false;
        }

        internal static bool IsTrue(this ushort value)
        {
            return value == 1 ? true : false;
        }

        internal static bool IsTrue(this uint value)
        {
            return value == 1 ? true : false;
        }

        internal static bool Between(this int value, int v1, int v2)
        {
            return value >= v1 && value <= v2;
        }

        internal static bool Between(this byte value, byte v1, byte v2)
        {
            return value >= v1 && value <= v2;
        }

        /// <summary>
        /// Will convert an angle to radians
        /// </summary>
        /// <param name="input">Angle in degrees</param>
        /// <returns>Angle in Radians</returns>
        internal static double ToRadians(this double input)
        {
            return input * (Math.PI / 180.0);
        }

        /// <summary>
        /// Will convert an angle to degrees
        /// </summary>
        /// <param name="angle">Angle in Radians</param>
        /// <returns>Angle in Degrees</returns>
        internal static double ToDegrees(this double angle)
        {
            return angle * (180.0 / Math.PI);
        }

        internal static void UpdateDictionary<TKey, TValue>(this IDictionary<TKey, TValue> dictionary, TKey key, TValue value)
        {
            if (dictionary.ContainsKey(key))
                dictionary[key] = value;
            else
                dictionary.Add(key, value);
        }

    }
}
