using EW.FlightSimulator.Common.Units;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna.Map
{
    public class MapBoxBuilder : IMapBuilder
    {
        private string url = "https://api.mapbox.com/styles/v1/mapbox/{0}/static/{1}/{2}/{3}?access_token={4}&logo=false";
        private string api;
        private GeoPosition startingPosition;
        private GeoPosition endingPosition;
        private IList<GeoPosition> path;

        private MapBoxBuilder(string api)
        {
            this.api = api;
            startingPosition = new GeoPosition(0, 0);
            endingPosition = new GeoPosition(0, 0);
            path = new List<GeoPosition>();
        }

        public static IMapBuilder CreateBuilder(string api)
        {
            if (string.IsNullOrWhiteSpace(api))
                throw new ArgumentNullException("api", "API Key must be provided");

            return new MapBoxBuilder(api);
        }

        public void SetOptions(MapOptions options)
        {
            startingPosition = options.StartingPoint;
            endingPosition = options.EndingPoint;
            path = options.Path;
        }

        public void SetOptions(Action<MapOptions> configureOptions)
        {
            var options = new MapOptions();
            configureOptions(options);
            SetOptions(options);
        }

        public Image GetLargeMap()
            => GetLargeMapAsync().Result;

        public async Task<Image> GetLargeMapAsync()
        {
            var type = "satellite-streets-v10";
            var path = GetEncodedPath();
            var pointA = $"pin-m-airport+00ff80({startingPosition.Long.DecimalDegrees:#00.0000},{startingPosition.Lat.DecimalDegrees:00.0000})";
            var pointB = $"pin-m-airport+ff0000({endingPosition.Long.DecimalDegrees:#00.0000},{endingPosition.Lat.DecimalDegrees:00.0000})";

            var mapURL = string.Format(url, type, string.Join(",", path, pointA, pointB), "auto", "496x250", api);

            return await GetImage(mapURL);
        }

        public Image GetSmallMap()
            => GetSmallMapAsync().Result;

        public async Task<Image> GetSmallMapAsync()
        {
            var centerpoint = GeoPosition.GetCentralGeoPosition(new List<GeoPosition>() { startingPosition, endingPosition });

            var type = "outdoors-v10";
            var pointA = $"pin-s-a+00ff80({startingPosition.Long.DecimalDegrees:#00.0000},{startingPosition.Lat.DecimalDegrees:00.0000})";
            var pointB = $"pin-s-b+ff0000({endingPosition.Long.DecimalDegrees:#00.0000},{endingPosition.Lat.DecimalDegrees:00.0000})";
            var center = $"{centerpoint.Long.DecimalDegrees:#00.0000},{centerpoint.Lat.DecimalDegrees:00.0000},0,0,0";

            var mapURL = string.Format(url, type, string.Join(",", pointA, pointB), center, "80x80", api);

            return await GetImage(mapURL);
        }

        private async Task<Image> GetImage(string getURL)
        {
            if (getURL.Length > 8192)
                throw new ApplicationException("The following URL is too long : " + getURL);

            Image img;

            using (HttpClient hc = new HttpClient())
            {
                hc.Timeout = TimeSpan.FromSeconds(10);
                var response = await hc.GetByteArrayAsync(getURL);

                using (MemoryStream ms = new MemoryStream(response))
                {
                    img = Image.FromStream(ms);
                }
            }
            var newimage = new Bitmap(img);

            return newimage;

        }

        private string GetEncodedPath()
        {
            var sb = new StringBuilder();

            if (path.Count == 0)
                return string.Empty;

            var initial = "path-5+00ffff-0.5";

            int lastLat = 0;
            int lastLng = 0;

            foreach (var point in path)
            {
                int lat = (int)Math.Round(point.Lat.DecimalDegrees * 1E5);
                int lng = (int)Math.Round(point.Long.DecimalDegrees * 1E5);
                Encode(sb, lat - lastLat);
                Encode(sb, lng - lastLng);
                lastLat = lat;
                lastLng = lng;
            }

            var poly = WebUtility.UrlEncode(sb.ToString());

            return initial + "(" + poly + ")";

        }

        private void Encode(StringBuilder sb, int diff)
        {
            var shifted = diff << 1;
            if (diff < 0)
                shifted = ~shifted;

            var rem = shifted;
            while (rem >= 0x20)
            {
                sb.Append((char)((0x20 | (rem & 0x1f)) + 63));
                rem >>= 5;
            }
            sb.Append((char)(rem + 63));
        }

        public void Reset()
        {
            startingPosition = new GeoPosition(0, 0);
            endingPosition = new GeoPosition(0, 0);
            path = new List<GeoPosition>();
        }
    }
}
