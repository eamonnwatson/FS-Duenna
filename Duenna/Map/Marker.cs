using System.Drawing;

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
