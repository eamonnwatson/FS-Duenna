using EW.Duenna.Enums;
using EW.FlightSimulator.AirportFinder;
using EW.FlightSimulator.Common.Connector;
using EW.FlightSimulator.Common.Data;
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
        #region Fields
        private readonly IFlightSimConnector connector;
        private IState state;
        #endregion

        public event EventHandler<MonitorEventArgs> DataReceived;
        //public event EventHandler BatonStarted;
        //public event EventHandler BatonDropped;

        private Baton baton;

        public Monitor(IFlightSimConnector sim)
        {
            state = new PreBatonState();
            connector = sim;

            connector.SimulatorDataReceived += Sim_SimulatorDataReceived;
            connector.SimulatorError += Sim_SimulatorError;
        }

        public void Start()
            => connector.Open();

        public void Stop()
            => connector.Close();
        
        private void Sim_SimulatorDataReceived(object sender, SimEventArgs e)
        {
            var data = state.UpdateState(e.Data, baton);
            state = data.Item1;

            DataReceived?.Invoke(this, new MonitorEventArgs(data.Item2));
        }

        private void Sim_SimulatorError(object sender, SimErrorArgs e)
        {
            throw new NotImplementedException();
        }

    }
}
