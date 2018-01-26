using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;

namespace EW.Duenna.Map
{
    internal interface IMapBuilder
    {
        IMapBuilder AddMarkers(IEnumerable<Marker> markers);
        IMapBuilder AddPath(PolyLine polyLine);
        Task<Image> RenderAsync();
        IMapBuilder SetCenter(double lat, double @long);
        IMapBuilder SetImageFormat(MapImageFormat format);
        IMapBuilder SetMapType(MapType type);
        IMapBuilder SetSize(int height, int width);
        IMapBuilder SetZoom(int zoom);
    }
}