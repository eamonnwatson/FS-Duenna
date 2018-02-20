using EW.FlightSimulator.Common.Interfaces;
using System;

namespace EW.FlightSimulator.Common.Data
{
    /// <summary>
    /// Data Transport Object containing all Simulator data from Flight Simulator
    /// </summary>
    public sealed class FSData
    {
        /// <summary>
        /// System DateTime UTC that the data was gathered
        /// </summary>
        public DateTime DataDateTime { get; internal set; }
        public SimulatorData Simulator { get; internal set; }
        public AircraftData Aircraft { get; internal set; }
        public WeatherData Weather { get; internal set; }
        public long WatchDog { get; internal set; }
        public IFlightSimConnector SimConnector { get; internal set; }

        internal FSData() { }

        public override string ToString()
            => $"{DataDateTime.ToString("yyyy-MM-dd hh:mm:ss")} : {Simulator} - {Aircraft} - {Weather} - {WatchDog.ToString()}";
    }

}