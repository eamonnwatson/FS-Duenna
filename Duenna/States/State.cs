using EW.Duenna.Enums;
using EW.FlightSimulator.AirportFinder;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna.States
{
    abstract class State
    {
        protected Baton baton;
        protected DuennaConfiguration configuration;
        protected MonitorData outputMonitorData;
        protected FSData lastFSData;
        protected AirportFinder finder;
        protected StateFactory stateFactory;
        protected ILogger logger;

        protected bool start;
        protected bool stop;

        protected Action<Image, string> triggerValidation;
        protected Action triggerAutoBatonDisarming;

        public State(StateConstructorData data)
        {
            baton = data.Baton;
            configuration = data.DuennaConfiguration;
            triggerValidation = data.ValidationMethod;
            triggerAutoBatonDisarming = data.AutoBatonDisarmMethod;
            finder = data.Finder;
            logger = data.Logger;

            stateFactory = new StateFactory(data);
        }

        public void UpdateConfiguration(DuennaConfiguration config)
            => configuration = config;

        public StateData ProcessData(FSData data)
        {
            lastFSData = data;

            // Get closest airport to current location
            var airport = finder.FindClosestAirport(data.Aircraft.Position, data.Simulator.SimulatorVersion);

            // set initial monitor data
            outputMonitorData = new MonitorData()
            {
                AircraftName = data.Aircraft.Name,
                AircraftEngineCount = data.Aircraft.EngineCount,
                AircraftEngineType = data.Aircraft.EngineType,
                ClosestAirport = airport,
                FlightSimDateTime = data.Simulator.DateTimeZulu,
                FlightSimulator = data.Simulator.SimulatorVersion.ShortName,
                FSUIPCConnected = data.Simulator.FSUIPCVersionHumanReadable,
                Position = data.Aircraft.Position,
                WatchDog = data.WatchDog,
                Altitude = data.Aircraft.TrueAltitude,
                GroundSpeed = data.Aircraft.GroundSpeed,
                FlightStatus = FlightStatus.VALID,
                WindDirection = data.Weather.WindDirection,
                WindSpeed = data.Weather.WindSpeed,
                TrueAirSpeed = data.Aircraft.TrueAirspeed
            };


            // return the current state and the data
            return new StateData() { State = GetState(data), MonitorData = outputMonitorData };
        }

        public void Start()
            => start = true;

        public void Stop()
            => stop = true;

        protected abstract State GetState(FSData data);

        protected void StartBaton(FSData data)
        {
            baton.StartBaton(data);
            outputMonitorData.BatonGrabbed = baton.StartLocation.SystemDateTime;
            baton.AutoBaton = configuration.AutoBaton;
            baton.DisableAP = configuration.DisableAutopilot;
            try
            {
                data.SimConnector.DisplayMessage("Starting Baton, Go", 5);
            }
            catch (Exception ex)
            {
                logger.LogError(ex);
            }
        }

        protected async void CreateValidationImages()
        {

            // because the end baton internet time is captured asynchronously, it is possible baton may not be complete by this time.  Wait until it is before creating
            // validation files.
            while (!baton.IsCompleted)
            {
                await Task.Delay(50);
            }

            Image image = null;
            string text = string.Empty;

            try
            {
                text = configuration.TextBuilder
                                            .AddBatonData(baton)
                                            .Build();

                image = await configuration.ImageBuilder
                                                    .Initialize()
                                                    .AddBatonData(baton)
                                                    .BuildAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex);
            }

            triggerValidation?.Invoke(image, text);

        }

    }
}
