using EW.FlightSimulator.Common.Connector;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Interfaces
{
    public interface IFlightSimConnector
    {
        /// <summary>
        /// When Simulator data has been retrieved, this event is called.
        /// </summary>
        event EventHandler<SimEventArgs> SimulatorDataReceived;

        /// <summary>
        /// When a simulator error has been retreived, this event is called.
        /// </summary>
        event EventHandler<SimErrorArgs> SimulatorError;

        /// <summary>
        /// The Version of Flight simulator currently connected to.  Will return UNKNOWN if not connected.
        /// </summary>
        IFlightSim FSVersion { get; }


        /// <summary>
        /// The currently loaded Aircraft config file.
        /// </summary>
        IAircraftConfig AircraftConfig { get; }

        void Open();
        void Close();
        void SetAutopilot(bool value);
        void SetDateTime(DateTime value);
        void DisplayMessage(string message, short duration);
        void FillFuel();
    }
}
