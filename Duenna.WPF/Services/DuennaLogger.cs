using EW.FlightSimulator.Common;
using EW.FlightSimulator.Common.Interfaces;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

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
            var sb = new StringBuilder();
            sb.Append(memberName);
            sb.Append($" : Exception - [{exception.GetType().Name}]");
            if (exception.InnerException != null)
                sb.Append($" - Inner Exception - [{exception.InnerException.GetType().Name}]");
            sb.AppendLine();
            sb.AppendLine("\tException Message : " + exception.Message);
            if (exception.InnerException != null)
                sb.AppendLine("\tInner Exception Message : " + exception.InnerException.Message);
            if (exception.StackTrace != null)
            {
                sb.AppendLine("----- Exception Stack Trace -----");
                sb.AppendLine("\t" + exception.StackTrace.Replace(Environment.NewLine, Environment.NewLine + "\t"));
            }
            if (exception.InnerException != null && exception.InnerException.StackTrace != null)
            {
                sb.AppendLine("----- Inner Exception Stack Trace -----");
                sb.AppendLine("\t\t" + exception.InnerException.StackTrace.Replace(Environment.NewLine, Environment.NewLine + "\t\t"));
            }
            sb.AppendLine(new string('-', 60));

            Log(sb.ToString());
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
