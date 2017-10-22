using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Connector
{
    public interface IFlightSimulator
    {
        event EventHandler<SimEventArgs> SimulatorDataReceived;
        event EventHandler<SimErrorArgs> SimulatorError;

        FlightSimVersion FSVersion { get; }
        string FlightSimulatorPath { get; }
        void Open();
        void Close();
        void SetAutopilot(bool value);

    }
}
