using EW.FlightSimulator.Common.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Connector
{
    class FlightSimFactory
    {
        private Dictionary<FSUIPCFSVersion, IFlightSim> dictionary = new Dictionary<FSUIPCFSVersion, IFlightSim>();

        internal void Register<TFlightSim>(FSUIPCFSVersion fsversion, IFlightSim flightsim) =>
            dictionary.Add(fsversion, flightsim);

        internal IFlightSim GetFlightSim(FSUIPCFSVersion version)
        {
            if (!dictionary.TryGetValue(version, out IFlightSim value))
                return UnknownFlightSimulator.Instance;

            return value;
        }
    }
}
