using EW.Duenna.Enums;
using EW.Duenna.SimFiles;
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
        private readonly IFlightSimulator sim;
        private DuennaMode mode;
        private Baton baton;
        private readonly SimConfigUtility configUtility = new SimConfigUtility();
        private ISimConfig simConfig;
        #endregion

        public bool AutoBaton { get; set; } = false;
        public bool BatonWingman { get; set; } = false;
        public bool AutopilotStatus { get; set; } = true;
        public string ConfigPath { get; set; }

        public event EventHandler DataReceived;
        public event EventHandler BatonStarted;
        public event EventHandler BatonDropped;

        public Monitor(IFlightSimulator simulator)
        {
            sim = simulator;

            sim.SimulatorDataReceived += Sim_SimulatorDataReceived;
            sim.SimulatorError += Sim_SimulatorError;

            mode = DuennaMode.PRE_BATON;
        }

        public void Start()
        {
            sim.Open();
            simConfig = configUtility.GetConfig(sim.FSVersion, ConfigPath);
            simConfig.Parse();
        }

        private void Sim_SimulatorDataReceived(object sender, SimEventArgs e)
        {
            var data = e.Data;
            var closestAirport = Finder.FindClosestAirport(data.Aircraft.Position, data.Simulator.SimulatorVersion);
            




        }

        private void Sim_SimulatorError(object sender, SimErrorArgs e)
        {
            throw new NotImplementedException();
        }
    }
}
