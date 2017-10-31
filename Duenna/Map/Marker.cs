using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using EW.FlightSimulator.Common.Units;

namespace EW.Duenna.Map
{
    internal struct Marker
    {
        internal MarkerSize Size { get; set; }
        internal Color Color { get; set; }
        internal string Label { get; set; }
        internal MapPoint Point { get; set; }
    }
}
