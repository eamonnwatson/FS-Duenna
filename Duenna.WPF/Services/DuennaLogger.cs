using EW.FlightSimulator.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Duenna.WPF.Services
{
    class DuennaLogger : ILogger
    {
        public bool Verbose { get; set; }

        public void Log(string message, bool info = false, [CallerMemberName] string memberName = null)
        {
            throw new NotImplementedException();
        }

        public void LogError(Exception exception, [CallerMemberName] string memberName = null)
        {
            throw new NotImplementedException();
        }

        public void LogIf(bool condition, string message, bool info = false, [CallerMemberName] string memberName = null)
        {
            throw new NotImplementedException();
        }

        public void LogIf(Func<bool> conditionFunction, string message, bool info = false, [CallerMemberName] string memberName = null)
        {
            throw new NotImplementedException();
        }
    }
}
