using EW.FlightSimulator.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common
{
    public class NullLogger : ILogger
    {
        public static NullLogger Instance => instance.Value;

        private static readonly Lazy<NullLogger> instance = new Lazy<NullLogger>(() => new NullLogger());

        static NullLogger() { }

        public void Log(string message, bool info = false)
        { }

        public void LogIf(bool condition, string message, bool info = false)
        { }

        public void LogIf(Func<bool> conditionFunction, string message, bool info = false)
        { }

        public void LogError(Exception exception)
        { }
    }
}
