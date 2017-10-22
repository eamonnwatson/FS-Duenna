using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.FlightSimulator.Common.Units;
using System.Net.Http;
using System.IO;

namespace EW.Duenna.Map
{
    internal class GoogleMapProvider : IMapProvider
    {
        public int Height { get; }
        public int Width { get; }
        public int Zoom { get; }
        public Latitude LatCenter { get; }
        public Longitude LongCenter { get; }
        public MapImageFormat ImageFormat { get; }
        public MapType MapType { get; }
        public IEnumerable<Marker> Markers { get; }
        public PolyLine Path { get; }

        public GoogleMapProvider(int height, int width, int zoom, Latitude latitude, Longitude longitude, MapImageFormat format, MapType type, IEnumerable<Marker> markers, PolyLine poly)
        {
            if (height < 0 || height > 480) throw new ArgumentException("Height must be between 0 and 480 pixels", "height");
            if (width < 0 || width > 640) throw new ArgumentException("Width must be between 0 and 480 pixels", "width");
            if (zoom < 0 || zoom > 21) throw new ArgumentException("Zoom must be between 0 and 21", "zoom");

            if (!markers.Any()) throw new ArgumentException("No markers were added", "markers");

            Height = height;
            Width = width;
            Zoom = zoom;
            LatCenter = latitude;
            LongCenter = longitude;
            ImageFormat = format;
            MapType = type;
            Markers = markers;
            Path = poly;

        }

        public async Task<Image> RenderAsync()
        {
            var url = GetRenderURL();
            Image img;

            using (HttpClient hc = new HttpClient())
            {
                hc.Timeout = TimeSpan.FromSeconds(10);
                var response = await hc.GetByteArrayAsync(url);

                using (MemoryStream ms = new MemoryStream(response))
                {
                    img = Image.FromStream(ms);
                }
            }

            return img;
        }

        private string GetRenderURL()
        {
            string mapURL = "https://maps.googleapis.com/maps/api/staticmap?";
            string center = string.Empty;
            string zoom = string.Empty;
            string size = string.Empty;
            string format = string.Empty;
            string type = string.Empty;
            string mrkrs = string.Empty;
            string path = string.Empty;
            string api = string.Empty;

            if (LatCenter.DecimalDegrees != 0 || LongCenter.DecimalDegrees != 0)
                center = $"center={LatCenter.DecimalDegrees:00.000000},{LongCenter.DecimalDegrees:#00.000000}";

            if (Zoom != -1)
                zoom = $"&zoom={Zoom}";

            if (string.IsNullOrWhiteSpace(center))
                zoom = zoom.TrimStart('&');

            size = $"&size={Width}x{Height}";

            if (string.IsNullOrWhiteSpace(center) || string.IsNullOrWhiteSpace(zoom))
                size = size.TrimStart('&');

            if (ImageFormat != MapImageFormat.PNG8)
            {
                switch (ImageFormat)
                {
                    case MapImageFormat.PNG32:
                        format = "&format=png32";
                        break;
                    case MapImageFormat.GIF:
                        format = "&format=gif";
                        break;
                    case MapImageFormat.JPG:
                        format = "&format=jpg";
                        break;
                    case MapImageFormat.JPG_BASELINE:
                        format = "&format=jpg-baseline";
                        break;
                    default:
                        break;
                }
            }

            if (MapType != MapType.ROADMAP)
            {
                switch (MapType)
                {
                    case MapType.SATELLITE:
                        type = "&maptype=satellite";
                        break;
                    case MapType.TERRAIN:
                        type = "&maptype=terrain";
                        break;
                    case MapType.HYBRID:
                        type = "&maptype=hybrid";
                        break;
                    default:
                        break;
                }
            }

            foreach (var item in Markers)
            {
                string marker = "&markers=";

                if (item.Size != MarkerSize.NORMAL)
                {
                    switch (item.Size)
                    {
                        case MarkerSize.TINY:
                            marker += "size:tiny|";
                            break;
                        case MarkerSize.MID:
                            marker += "size:mid|";
                            break;
                        case MarkerSize.SMALL:
                            marker += "size:small|";
                            break;
                        default:
                            break;
                    }
                }

                if (item.Color != default(Color))
                    marker += "color:0x" + ConvertToHex(item.Color) + "|";

                if (!string.IsNullOrWhiteSpace(item.Label))
                    marker += "label:" + item.Label + "|";

                marker += $"{item.Point.Latitude.DecimalDegrees:00.000000},{item.Point.Longitude.DecimalDegrees:#00.000000}";

                mrkrs += marker;
            }

            if (Path != null)
            {
                path = "&path=";

                if (Path.Weight != 5)
                    path += $"weight:{Path.Weight}|";

                if (Path.Color != default(Color))
                    path += "color:0x" + ConvertToHexAlpha(Path.Color) + "|";

                if (Path.FillColor != default(Color))
                    path += "fillcolor:0x" + ConvertToHexAlpha(Path.FillColor) + "|";

                if (Path.Geodesic)
                    path += "geodesic:true|";

                if (Path.EncodePoints)
                {
                    path += "enc:" + Path.EncodePolyline();
                }
                else
                {
                    foreach (var item in Path.Points)
                    {
                        path += $"{item.Latitude.DecimalDegrees:00.000000},{item.Longitude.DecimalDegrees:#00.000000}|";
                    }

                    path = path.TrimEnd('|');
                }
            }
            api = "&key=" + GetKey();

            return mapURL + center + zoom + size + format + type + mrkrs + path + api;

        }

        private string ConvertToHex(Color c)
        {
            return c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2");
        }

        private string ConvertToHexAlpha(Color c)
        {
            return c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2") + c.A.ToString("X2");
        }

        private string GetKey()
        {
            var key = new byte[] { 65, 73, 122, 97, 83, 121, 66, 74, 107, 90,
                                    75, 68, 101, 67, 118, 98, 118, 105, 113,
                                    103, 97, 113, 100, 120, 105, 54, 77, 69, 55,
                                    117, 106, 50, 120, 82, 111, 77, 119, 114, 111 };

            return Encoding.ASCII.GetString(key);
        }

    }
}
