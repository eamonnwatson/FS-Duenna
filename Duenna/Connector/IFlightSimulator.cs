using EW.Duenna.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna.Connector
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
