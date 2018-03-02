using EW.FlightSimulator.AirportFinder;
using EW.FlightSimulator.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna.States
{
    class StateConstructorData
    {
        public Baton Baton { get; set; }
        public DuennaConfiguration DuennaConfiguration { get; set; }
        public Action<Image, string> ValidationMethod { get; set; }
        public Action AutoBatonDisarmMethod { get; set; }
        public AirportFinder Finder { get; set; }
        public ILogger Logger { get; set; }
    }
}
