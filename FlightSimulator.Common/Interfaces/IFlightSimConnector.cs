using EW.FlightSimulator.Common.Connector;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Enums;
using EW.FlightSimulator.Common.Export;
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

        string CustomINILocation { get; set; }

        void Open();
        void Close();
        void AttachLogger(ILogger logger);
        void AttachExporter(IFSExport export);
        void SetAutopilot(bool value);
        void SetDateTime(DateTime value);
        void DisplayMessage(string message, short duration);
        void FillFuel();
    }
}
