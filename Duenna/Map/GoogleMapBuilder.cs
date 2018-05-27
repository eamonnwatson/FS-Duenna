//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.IO;
//using System.Net.Http;
//using System.Text;
//using System.Threading.Tasks;

//namespace EW.Duenna.Map
//{
//    public sealed class GoogleMapBuilder : IMapBuilder, IExpectMapSize, IExpectMapZoom, IExpectMapCenter, IExpectMapImageFormat, IExpectMapType, IExpectMapMarkers, 
//        IExpectMapPath, IExpectBuild
//    {
//        private string url = "https://maps.googleapis.com/maps/api/staticmap?{0}{1}{2}{3}{4}{5}{6}{7}";
//        private string apiKey;
//        private int height;
//        private int width;
//        private int zoom;
//        private double latitude;
//        private double longitude;
//        private MapImageFormat imageFormat = MapImageFormat.PNG8;
//        private MapType mapType = MapType.ROADMAP;
//        private List<Marker> markers;
//        private PolyLine path;

//        private GoogleMapBuilder(string api)
//        {
//            apiKey = api;
//        }

//        public static IMapBuilder CreateBuilder(string api)
//        {
//            if (string.IsNullOrWhiteSpace(api))
//                throw new ArgumentNullException("api", "API Key must be provided");

//            return new GoogleMapBuilder(api);
//        }
          
//        public IExpectMapSize Initialize()
//        {
//            height = 0;
//            width = 0;
//            zoom = -1;
//            latitude = 0;
//            longitude = 0;
//            imageFormat = default(MapImageFormat);
//            mapType = default(MapType);
//            markers = new List<Marker>();
//            path = default(PolyLine);

//            return this;
//        }

//        public IExpectMapZoom SetSize(int height, int width)
//        {
//            if (height < 0 || height > 480) throw new ArgumentException("Height must be between 0 and 480 pixels", "height");
//            if (width < 0 || width > 640) throw new ArgumentException("Width must be between 0 and 640 pixels", "width");

//            this.height = height;
//            this.width = width;

//            return this;
//        }

//        public IExpectMapCenter SetZoom(int zoom)
//        {
//            if (zoom < 0 || zoom > 21) throw new ArgumentException("Zoom must be between 0 and 21", "zoom");
//            this.zoom = zoom;
//            return this;
//        }

//        public IExpectMapCenter NoZoom()
//        {
//            return this;
//        }

//        public IExpectMapImageFormat SetCenter(double lat, double @long)
//        {
//            if (lat < -90 || lat > 90) throw new ArgumentException("Latitude must be between -90 and 90 degreed", "lat");
//            if (@long < -180 || @long > 180) throw new ArgumentException("Longitude must be between -180 and 180 degrees", "@long");

//            latitude = lat;
//            longitude = @long;

//            return this;
//        }

//        public IExpectMapImageFormat NoCenter()
//        {
//            return this;
//        }

//        public IExpectMapType SetImageFormat(MapImageFormat format)
//        {
//            imageFormat = format;
//            return this;
//        }

//        public IExpectMapMarkers SetMapType(MapType type)
//        {
//            mapType = type;
//            return this;
//        }

//        public IExpectMapMarkers AddMarkers(IEnumerable<Marker> markers)
//        {
//            this.markers.AddRange(markers);
//            return this;
//        }

//        public IExpectMapMarkers AddMarker(Marker marker)
//        {
//            markers.Add(marker);

//            return this;
//        }

//        public IExpectMapMarkers AddMarker(MarkerSize size, Color color, string label, double lat, double @long)
//        {
//            markers.Add(new Marker()
//            {
//                Size = size,
//                Color = color,
//                Label = label,
//                Point = new MapPoint(lat, @long)
//            });

//            return this;
//        }

//        public IExpectBuild AddPath(PolyLine polyLine)
//        {
//            path = polyLine;
//            return this;
//        }

//        public Image Render()
//            => RenderAsync().Result;

//        public async Task<Image> RenderAsync()
//        {
//            var getURL = GetRenderURL();
//            //url = WebUtility.UrlEncode(url);

//            if (getURL.Length > 8192)
//                throw new ApplicationException("The following URL is too long : " + getURL);

//            Image img;

//            using (HttpClient hc = new HttpClient())
//            {
//                hc.Timeout = TimeSpan.FromSeconds(10);
//                var response = await hc.GetByteArrayAsync(getURL);

//                using (MemoryStream ms = new MemoryStream(response))
//                {
//                    img = Image.FromStream(ms);
//                }
//            }

//            return img;
//        }

//        private string GetRenderURL()
//        {          
//            var center = string.Empty;
//            var zoomStr = string.Empty;
//            var size = string.Empty;
//            var format = string.Empty;
//            var type = string.Empty;
//            var mrkrs = string.Empty;
//            var pathStr = string.Empty;
//            var api = string.Empty;

//            if (latitude != 0 || longitude != 0)
//                center = $"center={latitude:00.000000},{longitude:#00.000000}";

//            if (zoom != -1)
//                zoomStr = $"&zoom={zoom}";

//            if (string.IsNullOrWhiteSpace(center))
//                zoomStr = zoomStr.TrimStart('&');

//            size = $"&size={width}x{height}";

//            if (string.IsNullOrWhiteSpace(center) && string.IsNullOrWhiteSpace(zoomStr))
//                size = size.TrimStart('&');

//            switch (imageFormat)
//            {
//                case MapImageFormat.PNG32:
//                    format = "&format=png32";
//                    break;
//                case MapImageFormat.GIF:
//                    format = "&format=gif";
//                    break;
//                case MapImageFormat.JPG:
//                    format = "&format=jpg";
//                    break;
//                case MapImageFormat.JPG_BASELINE:
//                    format = "&format=jpg-baseline";
//                    break;
//                default:
//                    break;
//            }

//            switch (mapType)
//            {
//                case MapType.SATELLITE:
//                    type = "&maptype=satellite";
//                    break;
//                case MapType.TERRAIN:
//                    type = "&maptype=terrain";
//                    break;
//                case MapType.HYBRID:
//                    type = "&maptype=hybrid";
//                    break;
//                default:
//                    break;
//            }

//            foreach (var item in markers)
//            {
//                string marker = "&markers=";

//                if (item.Size != MarkerSize.NORMAL)
//                {
//                    switch (item.Size)
//                    {
//                        case MarkerSize.TINY:
//                            marker += "size:tiny|";
//                            break;
//                        case MarkerSize.MID:
//                            marker += "size:mid|";
//                            break;
//                        case MarkerSize.SMALL:
//                            marker += "size:small|";
//                            break;
//                        default:
//                            break;
//                    }
//                }

//                if (item.Color != default(Color))
//                    marker += "color:0x" + ConvertToHex(item.Color) + "|";

//                if (!string.IsNullOrWhiteSpace(item.Label))
//                    marker += "label:" + item.Label + "|";

//                marker += $"{item.Point.Latitude:00.000000},{item.Point.Longitude:#00.000000}";

//                mrkrs += marker;
//            }

//            if (path != null)
//            {
//                var sb = new StringBuilder();

//                sb.Append("&path=");

//                if (path.Weight != 5)
//                    sb.Append($"weight:{path.Weight}|");

//                if (path.LineColor != default(Color))
//                    sb.Append("color:0x" + ConvertToHexAlpha(path.LineColor) + "|");

//                if (path.FillColor != default(Color))
//                    sb.Append("fillcolor:0x" + ConvertToHexAlpha(path.FillColor) + "|");

//                if (path.Geodesic)
//                    sb.Append("geodesic:true|");

//                sb.Append(path.GetPoints());

//                pathStr = sb.ToString();
//            }

//            var key = "&key=" + apiKey;

//            return string.Format(url, center, zoomStr, size, format, type, mrkrs, pathStr, key);
//        }

//        private string ConvertToHex(Color c)
//            => c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2");
        
//        private string ConvertToHexAlpha(Color c)
//            => c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2") + c.A.ToString("X2");

//        public IExpectMapPath AddNoMarkers()
//        {
//            return this;
//        }

//        public IExpectBuild AddNoPath()
//        {
//            return this;
//        }

//        public IExpectMapPath NoMoreMarkers()
//        {
//            return this;
//        }
//    }
//}
