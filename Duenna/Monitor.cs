using EW.Duenna.Builders;
using EW.Duenna.Enums;
using EW.Duenna.Map;
using EW.Duenna.States;
using EW.FlightSimulator.AirportFinder;
using EW.FlightSimulator.Common.Connector;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;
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
        private readonly IFlightSimConnector connector;
        private Baton baton;
        private DuennaConfiguration duennaConfiguration;
        private State state;
        private MonitorData lastMonitorData;
        private FSData lastSimData;
        private Version version;

        public event EventHandler<MonitorEventArgs> DataReceived;
        public event EventHandler<ValidationEventArgs> ValidationReceived;

        public Monitor(IFlightSimConnector sim, Version programVersion)
        {
            version = programVersion;
            connector = sim;
            connector.SimulatorDataReceived += Sim_SimulatorDataReceived;
            connector.SimulatorError += Sim_SimulatorError;

            var gmapBuilder = GoogleMapBuilder
                .CreateBuilder("YOUR_GOOGLE_API_KEY");

            var tBuilder = TextBuilder
                .Initialize();

            var iBuilder = ImageBuilder
                .CreateBuilder(gmapBuilder);

            baton = new Baton { DuennaVersion = version };
            duennaConfiguration = new DuennaConfiguration() { AutoBaton = false, TextBuilder = tBuilder, ImageBuilder = iBuilder, ValidationEvent = ValidationReceived };
            state = new PreBatonState(baton, duennaConfiguration);
        }

        public void SetAutoBaton(bool autobaton)
        {
            duennaConfiguration.AutoBaton = autobaton;
            state.UpdateConfiguration(duennaConfiguration);
        }

        public void SetDisableAutopilot(bool disable)
        {
            duennaConfiguration.DisableAutopilot = disable;
            state.UpdateConfiguration(duennaConfiguration);
        }

        public void Start()
            => connector.Open();

        public void Stop()
            => connector.Close();
        
        public void TakeBaton()
        {
            duennaConfiguration.StartBaton = true;
        }

        public void DropBaton()
        {
            duennaConfiguration.StopBaton = true;
        }

        public void ResetBaton()
        {
            if (state is EndState || state is CrashedState)
            {
                baton = new Baton { DuennaVersion = version };
                state = new PreBatonState(baton, duennaConfiguration);
            }
        }

        private void Sim_SimulatorDataReceived(object sender, SimEventArgs e)
        {
            lastSimData = e.Data;

            // Process Data in the current state
            var data = state.ProcessData(e.Data);

            lastMonitorData = data.Item2;

            // set current state
            state = data.Item1;

            // Run event to notify client of current duenna data
            DataReceived?.Invoke(this, new MonitorEventArgs(lastMonitorData));
        }

        private void Sim_SimulatorError(object sender, SimErrorArgs e)
        {
            baton.LogError(lastSimData, e.Exception.Message);

            if (e.Exception.Error == FlightSimulatorError.CONNECTION_LOST)
            {
                if (state is BatonRunningState newState)
                {
                    newState.SimCrashed();
                    state = new EndState(baton, duennaConfiguration);
                }
            }

            DataReceived?.Invoke(this, new MonitorEventArgs(lastMonitorData));
        }

    }
}
