using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Interfaces
{
    public interface ILogger
    {
        bool Verbose { get; set; }

        void Log(string message, bool info = false, [CallerMemberName] string memberName = null);
        void LogIf(bool condition, string message, bool info = false, [CallerMemberName] string memberName = null);
        void LogIf(Func<bool> conditionFunction, string message, bool info = false, [CallerMemberName] string memberName = null);
        void LogError(Exception exception, [CallerMemberName] string memberName = null);
    }
}
