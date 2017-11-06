using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Data
{
    class FlightSimulator9 : IFlightSim
    {
    }

    class FlightSimulatorX : IFlightSim
    {
    }

    class UnknownFlightSimulator : IFlightSim
    {
        private static readonly Lazy<UnknownFlightSimulator> instance = new Lazy<UnknownFlightSimulator>(() => new UnknownFlightSimulator());
        private UnknownFlightSimulator() { }
        public static UnknownFlightSimulator Instance => instance.Value;
    }

}
