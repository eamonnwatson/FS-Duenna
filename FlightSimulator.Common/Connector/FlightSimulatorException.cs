using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Connector
{
    [Serializable]
    public class FlightSimulatorException : Exception
    {
        public DateTime ExceptionTime { get; }
        public FlightSimulatorError Error { get; }

        public FlightSimulatorException()
        {
            ExceptionTime = DateTime.UtcNow;
        }
        public FlightSimulatorException(string message) : base(message)
        {
            ExceptionTime = DateTime.UtcNow;
        }
        public FlightSimulatorException(string message, Exception inner) : base(message, inner)
        {
            ExceptionTime = DateTime.UtcNow;
        }
        public FlightSimulatorException(string message, FlightSimulatorError error) : base(message)
        {
            ExceptionTime = DateTime.UtcNow;
            Error = error;
        }
        public FlightSimulatorException(string message, Exception inner, FlightSimulatorError error) : base(message, inner)
        {
            ExceptionTime = DateTime.UtcNow;
            Error = error;
        }
        protected FlightSimulatorException(
            System.Runtime.Serialization.SerializationInfo info,
            System.Runtime.Serialization.StreamingContext context) : base(info, context) { }
    }
}
