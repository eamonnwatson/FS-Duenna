using Duenna.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Duenna.Connector
{
    public interface IFlightSimulator
    {
        FlightSimVersion FSVersion { get; }
        string FlightSimulatorPath { get; }
        void Open();
        void Close();
        void SetAutopilot(bool value);

    }
}
