using EW.Duenna.Enums;
using EW.FlightSimulator.AirportFinder;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna.States
{
    abstract class State
    {
        protected Baton baton;
        protected DuennaConfiguration configuration;
        protected MonitorData mData;
        protected FSData lastData;

        public State(Baton baton, DuennaConfiguration duennaConfiguration)
        {
            this.baton = baton;
            configuration = duennaConfiguration;
        }

        public void UpdateConfiguration(DuennaConfiguration config)
            => configuration = config;

        public Tuple<State, MonitorData> ProcessData(FSData data)
        {
            lastData = data;

            // Get closest airport to current location
            var airport = Finder.FindClosestAirport(data.Aircraft.Position, data.Simulator.SimulatorVersion);

            // set initial monitor data
            mData = new MonitorData()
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
            return Tuple.Create(GetState(data), mData);
        }

        protected abstract State GetState(FSData data);

        protected void StartBaton(FSData data)
        {
            var airport = Finder.FindClosestAirport(data.Aircraft.Position, data.Simulator.SimulatorVersion, true);
            baton.StartBaton(data, airport);
            data.SimConnector.DisplayMessage("Starting Baton, Go", 5);
        }

        protected void CreateValidationImages()
        {
            // run the image and text builders

            Task.Run(async () =>
            {
                var text = configuration.TextBuilder
                                            .AddBatonData(baton)
                                            .Build();

                var image = await configuration.ImageBuilder
                                                    .Initialize()
                                                    .AddBatonData(baton)
                                                    .BuildAsync();

                configuration.ValidationEvent?.Invoke(this, new ValidationEventArgs(image, text));
            });
        }
    }
}
