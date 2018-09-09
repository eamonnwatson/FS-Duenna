using EW.FlightSimulator.Common.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Interfaces
{
    /// <summary>
    /// Flight Simulator
    /// </summary>
    public interface IFlightSim
    {
        /// <summary>
        /// Full path to the simulator
        /// </summary>
        string FlightSimulatorPath { get; }

        /// <summary>
        /// Full path and name of the EXE file of the simulator
        /// </summary>
        string FSEXEVersion { get; }

        /// <summary>
        /// FSUIPC version needed to connect to this simulator
        /// </summary>
        string FSUIPCVersionNeeded { get; }

        /// <summary>
        /// Name of the flight simulator
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Number of seconds overspeed is allowed before Duenna leg failure
        /// </summary>
        int OverspeedTimeLimit { get; }

        /// <summary>
        /// Shortname of the flight simulator (eg FS9/FSX)
        /// </summary>
        string ShortName { get; }

        /// <summary>
        /// Simualtor Configuration information
        /// </summary>
        SimConfig SimulatorConfig { get; }

        /// <summary>
        /// Checks to ensure the FSUIPC Version meets requirements.
        /// </summary>
        /// <param name="fsuipc">FSUIPC Version used to conenct to flight simulator</param>
        /// <returns>True if FSUIPC Version meets requirements, false if it does not</returns>
        bool CheckFSUIPCVersion(Version fsuipc);
    }
}
