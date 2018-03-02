using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Interfaces
{
    public interface ILogger
    {
        void Log(string message, bool info = false);
        void LogIf(bool condition, string message, bool info = false);
        void LogIf(Func<bool> conditionFunction, string message, bool info = false);
        void LogError(Exception exception);
    }
}
