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
        IFlightSimulator sim;
        DuennaMode mode;
        Baton baton;

        public bool AutoBaton { get; set; } = false;
        public bool BatonWingman { get; set; } = false;
        public bool AutopilotStatus { get; set; } = true;

        public event EventHandler DataReceived;
        public event EventHandler BatonStarted;
        public event EventHandler BatonDropped;

        public Monitor(IFlightSimulator simulator)
        {
            sim = simulator;

            sim.SimulatorDataReceived += Sim_SimulatorDataReceived;
            sim.SimulatorError += Sim_SimulatorError;

            mode = DuennaMode.PRE_BATON;

            var config = new FS9Config(@"c:\Users\Eamonn\AppData\Roaming\Microsoft\FS9\fs9.cfg");
            config.Parse();
        }

        public void Start()
        {
            sim.Open();
        }

        private void Sim_SimulatorDataReceived(object sender, SimEventArgs e)
        {
            var data = e.Data;




            var closestAirport = Finder.FindClosestAirport(data.Aircraft.Position, data.Simulator.SimulatorVersion);
            var monitorData = new MonitorData()
            {
                Aircraft = data.Aircraft,
                ClosestAirport = closestAirport,
                Simulator = data.Simulator
            };



        }

        private void Sim_SimulatorError(object sender, SimErrorArgs e)
        {
            throw new NotImplementedException();
        }
    }
}
