using System;
using EW.FlightSimulator.Common.Data;

namespace EW.FlightSimulator.Common.Connector
{
    public class SimEventArgs : EventArgs
    {
        public FSData Data { get; }
        public SimEventArgs(FSData data)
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
