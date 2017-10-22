using EW.FlightSimulator.Common.Units;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna.Map
{
    internal interface IMapProvider
    {
        int Height { get; }
        int Width { get; }
        int Zoom { get; }
        Latitude LatCenter { get; }
        Longitude LongCenter { get; }
        MapImageFormat ImageFormat { get; }
        MapType MapType { get; }
        IEnumerable<Marker> Markers { get; }
        PolyLine Path { get; }

        Task<Image> RenderAsync();

    }
}
