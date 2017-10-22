using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Duenna.Connector
{
    [Serializable]
    public class FlightSimulatorException : Exception
    {
        public FlightSimulatorException() { }
        public FlightSimulatorException(string message) : base(message) { }
        public FlightSimulatorException(string message, Exception inner) : base(message, inner) { }
        protected FlightSimulatorException(
            System.Runtime.Serialization.SerializationInfo info,
            System.Runtime.Serialization.StreamingContext context) : base(info, context) { }
    }
}
