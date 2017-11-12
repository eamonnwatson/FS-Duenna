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

        public bool AutoBaton { get; set; } = false;
        public bool BatonWingman { get; set; } = false;
        public bool AutopilotStatus { get; set; } = true;
        public string ConfigPath { get; set; }

        public event EventHandler<MonitorEventArgs> DataReceived;
        public event EventHandler BatonStarted;
        public event EventHandler BatonDropped;

        public Monitor(IFlightSimConnector sim)
        {
            state = new PreBatonState();
            connector = sim;

            connector.SimulatorDataReceived += Sim_SimulatorDataReceived;
            connector.SimulatorError += Sim_SimulatorError;
        }

        public void Start()
        {
            connector.Open();
        }

        private void Sim_SimulatorDataReceived(object sender, SimEventArgs e)
        {
            var data = state.UpdateState(e.Data);
            state = data.Item1;

            DataReceived?.Invoke(this, new MonitorEventArgs(data.Item2));

//            var data = e.Data;
  //          var closestAirport = Finder.FindClosestAirport(data.Aircraft.Position, data.Simulator.SimulatorVersion);





           // SetupMonitorData(data, closestAirport);
        }

        private void Sim_SimulatorError(object sender, SimErrorArgs e)
        {
            throw new NotImplementedException();
        }

    }
}
