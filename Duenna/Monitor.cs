using EW.FlightSimulator.Common.Connector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna
{
    public class Monitor
    {
        DuennaConfiguration config;
        IFlightSimulator sim;

        public Monitor(IFlightSimulator simulator, DuennaConfiguration configuration)
        {
            config = configuration;
            sim = simulator;

            sim.SimulatorDataReceived += Sim_SimulatorDataReceived;
            sim.SimulatorError += Sim_SimulatorError;

        }

        private void Sim_SimulatorError(object sender, SimErrorArgs e)
        {
            throw new NotImplementedException();
        }

        private void Sim_SimulatorDataReceived(object sender, SimEventArgs e)
        {
            throw new NotImplementedException();
        }
    }
}
