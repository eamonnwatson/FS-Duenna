using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;
using System;
using System.Collections.Generic;

namespace EW.FlightSimulator.AirportFinder
{
    /// <summary>
    /// Factory Object to create a predicate to filter airport list based off simulator.
    /// </summary>
    class PredicateFactory
    {
        private Dictionary<Type, Func<AirportEntity, bool>> dictionary = new Dictionary<Type, Func<AirportEntity, bool>>();

        /// <summary>
        /// Creates an instance of the Predicate Factory and loads the predicates.
        /// </summary>
        public PredicateFactory()
        {
            Register(typeof(FlightSimulator9), new Func<AirportEntity, bool>(a => a.InFS9));
            Register(typeof(FlightSimulatorX), new Func<AirportEntity, bool>(a => a.InFSX));
            Register(typeof(FlightSimulatorX_SE), new Func<AirportEntity, bool>(a => a.InFSX));
            Register(typeof(Prepar3Dv1), new Func<AirportEntity, bool>(a => a.InFSX));
            Register(typeof(Prepar3Dv2), new Func<AirportEntity, bool>(a => a.InP3DV2));
            Register(typeof(Prepar3Dv3), new Func<AirportEntity, bool>(a => a.InP3DV2));
            Register(typeof(Prepar3Dv4), new Func<AirportEntity, bool>(a => a.InP3DV4));
            Register(typeof(Prepar3Dv5), new Func<AirportEntity, bool>(a => a.InP3DV4));
        }

        /// <summary>
        /// Retreives the predicates based on the running flight simulator
        /// </summary>
        /// <param name="flightsim">The Flight Simulator Object corresponding to the running flight simulator.
        /// This is retreived from the FS Connector object</param>
        /// <returns>Predicate Function</returns>
        public Func<AirportEntity, bool> GetPredicate(IFlightSim flightsim)
        {
            if (!dictionary.TryGetValue(flightsim.GetType(), out Func<AirportEntity, bool> value))
                return new Func<AirportEntity, bool>(a => a.InFSX);

            return value;
        }

        /// <summary>
        /// Registers the type of airport predicate
        /// </summary>
        /// <param name="flightSim">Type of flightsim</param>
        /// <param name="predicate">Function that takes an Airport Entity and returns a boolean</param>
        private void Register(Type flightSim, Func<AirportEntity, bool> predicate)
            => dictionary.Add(flightSim, predicate);
    }
}
