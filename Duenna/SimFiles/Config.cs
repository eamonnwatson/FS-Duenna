using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna.SimFiles
{
    class Config
    {
        public string Value { get; }
        public string ExpectedValue { get; }
        public string Message { get; private set; }
        public Config(string value, string expectedValue)
        {
            Value = value;
            ExpectedValue = expectedValue;
        }
        public bool Compare()
        {
            var comparer = new ConfigComparer();
            var comparison = comparer.Equals(Value, ExpectedValue);

            Message = $"{Value} [{(comparison ? "OK" : "NOT OK - SHOULD BE " + ExpectedValue)}]";

            return comparison;
        }
    }
}
