using System;
using Duenna.Data;

namespace Duenna.Connector
{
    public class SimEventArgs : EventArgs
    {
        public SimulatorData Data { get; }
        public SimEventArgs(SimulatorData data)
        {
            Data = data;
        }
    }
}
