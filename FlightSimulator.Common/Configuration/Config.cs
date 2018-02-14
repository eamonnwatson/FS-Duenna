using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Configuration
{
    /// <summary>
    /// Configuration Object used in Flight Sim Config File
    /// </summary>
    public class Config
    {
        /// <summary>
        /// Value used in the config file
        /// </summary>
        public string Value { get; }

        /// <summary>
        /// Expected Value
        /// </summary>
        public string ExpectedValue { get; }

        /// <summary>
        /// Is the config value equal to the expected value
        /// </summary>
        public bool IsValid { get; private set; }

        /// <summary>
        /// Message output for the config option
        /// </summary>
        public string Message { get; private set; }

        /// <summary>
        /// Static NullConfig object
        /// </summary>
        public static Config NullConfig => instance.Value;

        /// <summary>
        /// Holds NullConfig option
        /// </summary>
        private static readonly Lazy<Config> instance = new Lazy<Config>(() => new Config(string.Empty, string.Empty));
        
        /// <summary>
        /// Creates new Configuration Object
        /// </summary>
        /// <param name="value">The actual value taken from the file</param>
        /// <param name="expectedValue">The expected value</param>
        public Config(string value, string expectedValue)
        {
            Value = value;
            ExpectedValue = expectedValue;
            IsValid = Compare();
        }

        /// <summary>
        /// Compares the expected value and the actual value using custom comparer
        /// </summary>
        /// <returns>True if they match, false if they do not</returns>
        private bool Compare()
        {
            var comparer = new ConfigComparer();
            var comparison = comparer.Equals(Value, ExpectedValue);

            Message = $"{Value} [{(comparison ? "OK" : "NOT OK - SHOULD BE " + ExpectedValue)}]";

            return comparison;
        }
    }
}
