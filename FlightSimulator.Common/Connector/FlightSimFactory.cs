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
        internal IFlightSim GetFlightSim(ushort simVersion, byte simSpecificVersion)
        {
            switch (simVersion)
            {
                case 7:
                    return new FlightSimulator9();
                case 8:
                    if (simSpecificVersion < 10)
                        return new FlightSimulatorX();
                    else
                        return new FlightSimulatorX_SE();
                case 9:
                    return new Prepar3Dv1();
                case 10:
                    if (simSpecificVersion.Between(30, 39))
                        return new Prepar3Dv3();
                    else if (simSpecificVersion.Between(20, 29))
                        return new Prepar3Dv2();
                    else
                        return UnknownFlightSimulator.Instance;
                case 12:
                    if (simSpecificVersion.Between(40, 49))
                        return new Prepar3Dv4();
                    else
                        return UnknownFlightSimulator.Instance;
                default:
                    return UnknownFlightSimulator.Instance;
            }
        }
    }
}
