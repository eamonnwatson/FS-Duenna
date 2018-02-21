using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Interfaces
{
    public interface IFlightSim
    {
        string Name { get; }
        string ShortName { get; }
        string FlightSimulatorPath { get; }
        string FSEXEVersion { get; }
        int OverspeedTimeLimit { get; }
        ISimConfig SimulatorConfig { get; }
        DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy);
    }
}
