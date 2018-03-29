using EW.Duenna.Builders;
using EW.Duenna.Enums;
using EW.Duenna.Interfaces;
using EW.Duenna.Map;
using EW.Duenna.Properties;
using EW.Duenna.States;
using EW.FlightSimulator.AirportFinder;
using EW.FlightSimulator.Common;
using EW.FlightSimulator.Common.Connector;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna
{
    public class Monitor : IMonitor
    {
        private readonly AirportFinder airportFinder;
        private Baton baton;
        private readonly IFlightSimConnector connector;
        private DuennaConfiguration duennaConfiguration;
        private MonitorData lastMonitorData;
        private FSData lastSimData;
        private State state;
        private StateConstructorData stateConstructor;
        private Version version;
        private ILogger logger = NullLogger.Instance;
        private IList<ITracker> trackers = new List<ITracker>();
        private IReadOnlyList<byte> gk = new List<byte>() { 65, 73, 122, 97, 83, 121, 66, 68, 70, 72, 102, 51, 45, 90, 86, 85, 79, 45, 49, 69, 119, 95, 118, 51, 69, 54, 51, 77, 90, 102, 71, 87, 103, 81, 81, 77, 49, 80, 119 };

        public event EventHandler<MonitorEventArgs> DataReceived;
        public event EventHandler<ValidationEventArgs> ValidationReceived;
        public event EventHandler AutoBatonDisarmed;

        public Monitor(IFlightSimConnector sim, Version programVersion)
        {
            version = programVersion;
            connector = sim;
            connector.SimulatorDataReceived += Sim_SimulatorDataReceived;
            connector.SimulatorError += Sim_SimulatorError;

            var gmapBuilder = GoogleMapBuilder
                .CreateBuilder(Encoding.ASCII.GetString(gk.ToArray()));

            var tBuilder = TextBuilder
                .CreateBuilder();

            var iBuilder = ImageBuilder
                .CreateBuilder(gmapBuilder, Resources.DuennaIcon);

            airportFinder = new AirportFinder();

            baton = new Baton(version, airportFinder);
            duennaConfiguration = new DuennaConfiguration() { AutoBaton = false, TextBuilder = tBuilder, ImageBuilder = iBuilder };
            stateConstructor = new StateConstructorData()
            {
                Baton = baton,
                DuennaConfiguration = duennaConfiguration,
                ValidationMethod = TriggerValidationEvent,
                Finder = airportFinder,
                Logger = logger,
                AutoBatonDisarmMethod = () => AutoBatonDisarmed?.Invoke(this, new EventArgs())
            };
            state = new PreBatonState(stateConstructor);
        }

        public void AddTracker(ITracker tracker)
        {
            baton.AddTracker(tracker);
            trackers.Add(tracker);
        }

        public void AttachLogger(ILogger logger)
        {
            this.logger = logger;
            connector.AttachLogger(logger);
            baton.AttachLogger(logger);
            duennaConfiguration.ImageBuilder.AttachLogger(logger);
            stateConstructor.Logger = logger;
        }

        public void DropBaton()
            => state.Stop();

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

        public void ResetBaton()
        {
            if (state is EndState || state is CrashedState)
            {
                baton = new Baton(version, airportFinder);
                if (logger != NullLogger.Instance)
                    baton.AttachLogger(logger);

                foreach (var item in trackers)
                {
                    baton.AddTracker(item);
                }
                stateConstructor.Baton = baton;
                state = new PreBatonState(stateConstructor);
            }
        }

        public void Start()
            => connector.Open();

        public void Stop()
            => connector.Close();

        public void TakeBaton()
            => state.Start();

        public void TopUpFuel()
        {
            connector.FillFuel();
        }

        public void SyncDateTime()
        {
            connector.SetDateTime(DateTime.UtcNow);
        }

        private void Sim_SimulatorDataReceived(object sender, SimEventArgs e)
        {
            lastSimData = e.Data;

            // Process Data in the current state
            var data = state.ProcessData(e.Data);

            lastMonitorData = data.MonitorData;

            // set current state
            state = data.State;

            // Run event to notify client of current duenna data
            DataReceived?.Invoke(this, new MonitorEventArgs(lastMonitorData));
        }

        private void Sim_SimulatorError(object sender, SimErrorArgs e)
        {
            lastMonitorData.LastError = "Communication Error";
            baton.LogError(lastSimData, e.Exception.Message);
            logger.LogError(e.Exception);

            if (e.Exception.Error == FlightSimulatorError.CONNECTION_LOST)
            {
                if (state is BatonRunningState newState)
                {
                    newState.SimCrashed();
                    state = new EndState(stateConstructor);
                    lastMonitorData.State = DuennaState.CONNECTION_LOST;
                    lastMonitorData.FlightStatus = FlightStatus.CRASHED;
                    lastMonitorData.LastError = "Connection Lost";
                    lastMonitorData.NumBatonErrors++;
                    lastMonitorData.Messages.Add("Connection Lost");
                }
                else
                {
                    baton = new Baton(version, airportFinder);
                    if (logger != NullLogger.Instance)
                        baton.AttachLogger(logger);

                    foreach (var item in trackers)
                    {
                        baton.AddTracker(item);
                    }
                    stateConstructor.Baton = baton;
                    state = new PreBatonState(stateConstructor);
                    lastMonitorData.State = DuennaState.CONNECTION_LOST;
                    connector.Close();
                    // Trigger UI to go back to initial state.
                }
            }

            DataReceived?.Invoke(this, new MonitorEventArgs(lastMonitorData));
        }

        private void TriggerValidationEvent(Image image, string text)
        {
            ValidationReceived?.Invoke(this, new ValidationEventArgs(image, text));
        }

    }
}
