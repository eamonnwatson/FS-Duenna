using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;

namespace EW.Duenna.Map
{
    public interface IMapBuilder
    {
        void SetOptions(MapOptions options);
        void SetOptions(Action<MapOptions> configureOptions);
        Image GetLargeMap();
        Image GetSmallMap();
        Task<Image> GetLargeMapAsync();
        Task<Image> GetSmallMapAsync();
    }

    //public interface IMapBuilder
    //{
    //    IExpectMapSize Initialize();
    //}

    //public interface IExpectMapSize
    //{
    //    IExpectMapZoom SetSize(int height, int width);
    //}

    //public interface IExpectMapZoom
    //{
    //    IExpectMapCenter SetZoom(int zoom);
    //    IExpectMapCenter NoZoom();
    //}

    //public interface IExpectMapCenter
    //{
    //    IExpectMapImageFormat SetCenter(double lat, double @long);
    //    IExpectMapImageFormat NoCenter();
    //}

    //public interface IExpectMapImageFormat
    //{
    //    IExpectMapType SetImageFormat(MapImageFormat format);
    //}

    //public interface IExpectMapType
    //{
    //    IExpectMapMarkers SetMapType(MapType type);
    //}

    //public interface IExpectMapMarkers
    //{
    //    IExpectMapMarkers AddMarker(Marker marker);
    //    IExpectMapMarkers AddMarker(MarkerSize size, Color color, string label, double lat, double @long);
    //    IExpectMapMarkers AddMarkers(IEnumerable<Marker> markers);
    //    IExpectMapPath AddNoMarkers();
    //    IExpectMapPath NoMoreMarkers();
    //}

    //public interface IExpectMapPath
    //{
    //    IExpectBuild AddPath(PolyLine polyLine);
    //    IExpectBuild AddNoPath();
    //}

    //public interface IExpectBuild
    //{
    //    Image Render();
    //    Task<Image> RenderAsync();
    //}

}