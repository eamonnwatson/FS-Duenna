using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Config
{
    public class Config
    {
        public string Value { get; }
        public string ExpectedValue { get; }
        public bool IsValid { get; private set; }
        public string Message { get; private set; }
        public static Config NullConfig => instance.Value;

        private static readonly Lazy<Config> instance = new Lazy<Config>(() => new Config(string.Empty, string.Empty));
        
        public Config(string value, string expectedValue)
        {
            Value = value;
            ExpectedValue = expectedValue;
            IsValid = Compare();
        }

        private bool Compare()
        {
            var comparer = new ConfigComparer();
            var comparison = comparer.Equals(Value, ExpectedValue);

            Message = $"{Value} [{(comparison ? "OK" : "NOT OK - SHOULD BE " + ExpectedValue)}]";

            return comparison;
        }
    }
}
