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
        internal IFlightSim GetFlightSim(ushort simVersion, byte simSpecificVersion, string fsLocation)
        {
            switch (simVersion)
            {
                case 7:
                    return new FlightSimulator9(fsLocation);
                case 8:
                    if (simSpecificVersion < 10)
                        return new FlightSimulatorX(fsLocation);
                    else
                        return new FlightSimulatorX_SE(fsLocation);
                case 9:
                    return new Prepar3Dv1(fsLocation);
                case 10:
                    if (simSpecificVersion.Between(30, 39))
                        return new Prepar3Dv3(fsLocation);
                    else if (simSpecificVersion.Between(20, 29))
                        return new Prepar3Dv2(fsLocation);
                    else
                        return UnknownFlightSimulator.Instance;
                case 12:
                    if (simSpecificVersion.Between(40, 49))
                        return new Prepar3Dv4(fsLocation);
                    else
                        return UnknownFlightSimulator.Instance;
                default:
                    return UnknownFlightSimulator.Instance;
            }
        }
    }
}
