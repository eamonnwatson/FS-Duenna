using System;
using EW.Duenna.Data;

namespace EW.Duenna.Connector
{
    public class SimEventArgs : EventArgs
    {
        public SimulatorData Data { get; }
        public SimEventArgs(SimulatorData data)
        {
            Data = data;
        }
    }

    public class SimErrorArgs : EventArgs
    {
        public FlightSimulatorException Exception { get; }
        public SimErrorArgs(FlightSimulatorException ex)
        {
            Exception = ex;
        }
    }
}
