using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;

namespace EW.Duenna.Map
{
    interface IMapBuilder
    {
        IExpectMapSize Initialize();
    }

    interface IExpectMapSize
    {
        IExpectMapZoom SetSize(int height, int width);
    }

    interface IExpectMapZoom
    {
        IExpectMapCenter SetZoom(int zoom);
        IExpectMapCenter NoZoom();
    }

    interface IExpectMapCenter
    {
        IExpectMapImageFormat SetCenter(double lat, double @long);
        IExpectMapImageFormat NoCenter();
    }

    interface IExpectMapImageFormat
    {
        IExpectMapType SetImageFormat(MapImageFormat format);
    }

    interface IExpectMapType
    {
        IExpectMapMarkers SetMapType(MapType type);
    }

    interface IExpectMapMarkers
    {
        IExpectMapMarkers AddMarker(Marker marker);
        IExpectMapMarkers AddMarker(MarkerSize size, Color color, string label, double lat, double @long);
        IExpectMapMarkers AddMarkers(IEnumerable<Marker> markers);
        IExpectMapPath AddNoMarkers();
        IExpectMapPath NoMoreMarkers();
    }

    interface IExpectMapPath
    {
        IExpectBuild AddPath(PolyLine polyLine);
        IExpectBuild AddNoPath();
    }

    interface IExpectBuild
    {
        Image Render();
        Task<Image> RenderAsync();
    }
}