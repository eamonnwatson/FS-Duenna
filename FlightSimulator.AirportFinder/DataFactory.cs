using EW.FlightSimulator.AirportFinder.Properties;
using EW.FlightSimulator.Common.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.AirportFinder
{
    class DataFactory
    {
        private Dictionary<Type, byte[]> dictionary = new Dictionary<Type, byte[]>();

        public DataFactory()
        {
            Register(typeof(FlightSimulator9), Resources.airportsFS9);
            Register(typeof(FlightSimulatorX), Resources.airportsFSX);
            Register(typeof(FlightSimulatorX_SE), Resources.airportsFSX);
            Register(typeof(Prepar3Dv1), Resources.airportsP3D);
            Register(typeof(Prepar3Dv2), Resources.airportsP3D);
            Register(typeof(Prepar3Dv3), Resources.airportsP3D);
            Register(typeof(Prepar3Dv4), Resources.airportsP3D);
        }

        private void Register(Type flightSim, byte[] stream) =>
            dictionary.Add(flightSim, stream);

        internal MemoryStream GetMemoryStream(Type flightSim)
        {
            if (!dictionary.TryGetValue(flightSim, out byte[] value))
            {
                return new MemoryStream(Resources.airportsFSX);
            }

            return new MemoryStream(value);
        }
    }
}
