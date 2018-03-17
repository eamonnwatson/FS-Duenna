using EW.FlightSimulator.Common.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Interfaces
{
    public interface IFlightSim
    {
        string FlightSimulatorPath { get; }
        string FSEXEVersion { get; }
        string FSUIPCVersionNeeded { get; }
        string Name { get; }
        int OverspeedTimeLimit { get; }
        string ShortName { get; }
        SimConfig SimulatorConfig { get; }

        bool CheckFSUIPCVersion(Version fsuipc);
        //DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy);
    }
}
