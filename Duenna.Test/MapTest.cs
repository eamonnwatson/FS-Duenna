using System;
using System.Drawing;
using System.Drawing.Imaging;
using EW.Duenna.Map;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Duenna.Test
{
    [TestClass]
    public class MapTest
    {
        [TestMethod]
        public void BuildMapBox()
        {
            
            //var map = MaxboxMapBuilder.CreateBuilder("YOUR_MAPBOX_TOKEN").Initialize();

            //var output = map.SetSize(250, 496)
            //    .NoZoom()
            //    .NoCenter()
            //    .SetImageFormat(MapImageFormat.PNG32)
            //    .SetMapType(MapType.HYBRID)
            //    .AddMarker(TestData.GetMarkerA())
            //    .AddMarker(TestData.GetMarkerB())
            //    .NoMoreMarkers()
            //    .AddPath(TestData.GetPolyLine())
            //    .Render();

            //output.Save("mapboxtestimage.png", ImageFormat.Png);

            //Assert.IsTrue(output != null);

        }

        [TestMethod]
        public void BuildGoogle()
        {

            //var map = GoogleMapBuilder.CreateBuilder("YOUR_GOOGLE_API_KEY").Initialize();

            //var output = map.SetSize(250, 496)
            //    .NoZoom()
            //    .NoCenter()
            //    .SetImageFormat(MapImageFormat.PNG32)
            //    .SetMapType(MapType.HYBRID)
            //    .AddMarker(TestData.GetMarkerA())
            //    .AddMarker(TestData.GetMarkerB())
            //    .NoMoreMarkers()
            //    .AddPath(TestData.GetPolyLine())
            //    .Render();

            //output.Save("googletestimage.png", ImageFormat.Png);

            //Assert.IsTrue(output != null);

        }
    }
}
