using EW.FlightSimulator.Common;
using EW.FlightSimulator.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Duenna.WPF.Services
{
    class DuennaLogger : ILogger
    {
        private string logFile;
        private bool started = false;

        public bool Verbose { get; set; }

        public DuennaLogger(string path)
        {
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            logFile = Path.Combine(path, "duenna_" + DateTime.UtcNow.ToString("yyyyMMdd") + ".log");
        }

        public void Log(string message, bool info = false, [CallerMemberName] string memberName = null)
        {
            if (!info || (info && Verbose))
                Log($"{memberName} : {message}");
        }

        public void LogError(Exception exception, [CallerMemberName] string memberName = null)
        {
            var output = memberName + " : " + exception.Message;
            if (exception.InnerException != null)
                output += ", Inner Exception : " + exception.InnerException.Message;

            if (exception.StackTrace != null)
                output += Environment.NewLine + exception.StackTrace.Replace(Environment.NewLine, Environment.NewLine + "\t");

            Log(output);
        }

        public void LogIf(bool condition, string message, bool info = false, [CallerMemberName] string memberName = null)
        {
            if (!condition)
                return;

            if (!info || (info && Verbose))
                Log($"{memberName} : {message}");
        }

        public void LogIf(Func<bool> conditionFunction, string message, bool info = false, [CallerMemberName] string memberName = null)
        {
            if (!conditionFunction())
                return;

            if (!info || (info && Verbose))
                Log($"{memberName} : {message}");
        }

        private void Log(string message)
        {
            try
            {
                if (!started)
                    StartLog();

                File.AppendAllText(logFile, DateTime.UtcNow.ToLongString() + " : " + message + Environment.NewLine);
                if (message.Contains(Environment.NewLine))
                    File.AppendAllText(logFile, Environment.NewLine);

            }
            catch (Exception) { }
        }

        public void StartLog()
        {
            File.AppendAllText(logFile, "********* FS Duenna Version " + Assembly.GetExecutingAssembly().GetName(false).Version + " by Eamonn Watson *********" + Environment.NewLine);
            File.AppendAllText(logFile, "********* " + DateTime.UtcNow.ToLongString() + Environment.NewLine);
            if (Verbose)
                File.AppendAllText(logFile, "********* VERBOSE ACTIVE" + Environment.NewLine);

            started = true;
        }

    }
}
