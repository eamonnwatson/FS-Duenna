using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;

namespace EW.FlightSimulator.Common.Connector
{
    /// <summary>
    /// Factory used to retrieve FlightSimVersion
    /// </summary>
    sealed class FlightSimFactory
    {
        /// <summary>
        /// Retrieves the flight simulator version
        /// </summary>
        /// <param name="simVersion">Unsigned Short value from FSUIPC Offset #3308 (7=FS9,8=FSX,9=ESP,10=P3D,12=P3D64bit)</param>
        /// <param name="simSpecificVersion">Byte value from FSUIPC Offset #3124</param>
        /// <param name="fsLocation">Path to flight simulator from FSUIPC Offset #3E00</param>
        /// <returns>Flight Simulator Version Object</returns>
        public IFlightSim GetFlightSim(ushort simVersion, byte simSpecificVersion, string fsLocation)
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
                    if (simSpecificVersion.Between(50, 59))
                        return new Prepar3Dv5(fsLocation);
                    else if (simSpecificVersion.Between(40, 49))
                        return new Prepar3Dv4(fsLocation);
                    else
                        return UnknownFlightSimulator.Instance;
                //case 13:
                //    if (simSpecificVersion.Equals(110))
                //        return new FlightSim2020(fsLocation);
                //    else
                //        return UnknownFlightSimulator.Instance;
                default:
                    return UnknownFlightSimulator.Instance;
            }
        }
    }
}
