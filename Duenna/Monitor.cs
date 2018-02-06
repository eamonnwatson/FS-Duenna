using EW.Duenna.Enums;
using EW.Duenna.States;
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
        private Baton baton;
        private DuennaConfiguration duennaConfiguration;
        private State state;
        #endregion

        public event EventHandler<MonitorEventArgs> DataReceived;
        //public event EventHandler BatonStarted;
        //public event EventHandler BatonDropped;

        public Monitor(IFlightSimConnector sim)
        {
            connector = sim;
            connector.SimulatorDataReceived += Sim_SimulatorDataReceived;
            connector.SimulatorError += Sim_SimulatorError;

            baton = new Baton();
            duennaConfiguration = new DuennaConfiguration() { AutoBaton = false };
            state = new PreBatonState(baton, duennaConfiguration);
        }

        public void SetAutoBaton(bool autobaton)
        {
            duennaConfiguration.AutoBaton = autobaton;
            state.UpdateConfiguration(duennaConfiguration);
        }

        public void Start()
            => connector.Open();

        public void Stop()
            => connector.Close();
        
        public void GrabBaton()
        {

        }

        public void DropBaton()
        {

        }

        public void ResetBaton()
        {

        }

        private void Sim_SimulatorDataReceived(object sender, SimEventArgs e)
        {
            var data = state.ProcessData(e.Data);
            state = data.Item1;

            DataReceived?.Invoke(this, new MonitorEventArgs(data.Item2));
        }

        private void Sim_SimulatorError(object sender, SimErrorArgs e)
        {
            throw new NotImplementedException();
        }

    }
}
