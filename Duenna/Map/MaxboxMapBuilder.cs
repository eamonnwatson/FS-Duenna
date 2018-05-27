//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.IO;
//using System.Linq;
//using System.Net;
//using System.Net.Http;
//using System.Text;
//using System.Threading.Tasks;

//namespace EW.Duenna.Map
//{
//    public sealed class MaxboxMapBuilder : IMapBuilder, IExpectMapSize, IExpectMapZoom, IExpectMapCenter, IExpectMapImageFormat, IExpectMapType, IExpectMapMarkers,
//        IExpectMapPath, IExpectBuild
//    {
//        private string url = "https://api.mapbox.com/styles/v1/mapbox/{0}/static/{1}/{2}/{3}?access_token={4}&logo=false";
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

//        private MaxboxMapBuilder(string api)
//        {
//            apiKey = api;
//        }

//        public static IMapBuilder CreateBuilder(string api)
//        {
//            if (string.IsNullOrWhiteSpace(api))
//                throw new ArgumentNullException("api", "API Key must be provided");

//            return new MaxboxMapBuilder(api);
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
//            if (height < 0 || height > 1280) throw new ArgumentException("Height must be between 0 and 1280 pixels", "height");
//            if (width < 0 || width > 1280) throw new ArgumentException("Width must be between 0 and 1280 pixels", "width");

//            this.height = height;
//            this.width = width;

//            return this;
//        }

//        public IExpectMapCenter SetZoom(int zoom)
//        {
//            if (zoom < 0 || zoom > 20) throw new ArgumentException("Zoom must be between 0 and 20", "zoom");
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
//            var newimage = new Bitmap(img);

//            return newimage;
//        }

//        private string GetRenderURL()
//        {
           
//            var center = "auto";
//            var size = string.Empty;
//            var type = string.Empty;
//            var mrkrs = string.Empty;
//            var pathStr = string.Empty;

//            if (latitude != 0 || longitude != 0 || zoom != -1)
//                center = $"{longitude:#00.0000},{latitude:00.0000},{zoom},0,0";

//            size = $"{width}x{height}";

//            switch (mapType)
//            {
//                case MapType.SATELLITE:
//                    type = "satellite-v10";
//                    break;
//                case MapType.TERRAIN:
//                    type = "outdoors-v10";
//                    break;
//                case MapType.HYBRID:
//                    type = "satellite-streets-v10";
//                    break;
//                default:
//                    break;
//            }

//            foreach (var item in markers)
//            {
//                string marker = "";

//                switch (item.Size)
//                {
//                    case MarkerSize.MID:
//                        marker += "pin-l-";
//                        break;
//                    case MarkerSize.TINY:
//                    case MarkerSize.SMALL:
//                        marker += "pin-s-";
//                        break;
//                    case MarkerSize.NORMAL:
//                    default:
//                        marker += "pin-m-";
//                        break;
//                }
                
//                if (string.IsNullOrWhiteSpace(item.Label))
//                    marker += "airport+";
//                else
//                    marker += item.Label.ToLower() + "+";
                        

//                if (item.Color != default(Color))
//                    marker += ConvertToHex(item.Color);


//                marker += $"({item.Point.Longitude:#00.0000},{item.Point.Latitude:00.0000}),";

//                mrkrs += marker;
//            }

//            mrkrs = mrkrs.TrimEnd(',');

//            if (path != null)
//            {
//                var sb = new StringBuilder();

//                sb.Append("path-");
//                sb.Append($"{path.Weight}+");
//                sb.Append(ConvertToHex(path.LineColor) + "-");
//                sb.Append((path.LineColor.A / 255.0).ToString("0.00"));

//                var poly = path.EncodePolyline();
//                poly = WebUtility.UrlEncode(poly);

//                sb.Append($"({poly})");

//                pathStr = sb.ToString();

//                pathStr += "," + mrkrs;
//            }

//            return string.Format(url, type, pathStr, center, size, apiKey);
//        }

//        private string ConvertToHex(Color c)
//            => c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2");

//        private string ConvertToHexAlpha(Color c)
//            => c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2") + c.A.ToString("X2");


//    }
//}
