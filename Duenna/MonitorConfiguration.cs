using EW.Duenna.Interfaces;
using EW.FlightSimulator.AirportFinder;
using EW.FlightSimulator.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna
{
    public class MonitorConfiguration
    {
        public IFlightSimConnector FlightSim { get; set; }
        public Version ApplicationVersion { get; set; }
        public ITextBuilder TextBuilder { get; set; }
        public IImageBuilder ImageBuilder { get; set; }
        public AirportFinder AirportFinder { get; set; }

    }
}
