using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna.Map
{
    internal class PolyLine
    {
        public Color LineColor { get; }
        public Color FillColor { get; }
        public int Weight { get; }
        public bool Geodesic { get; }

        private bool encode;
        private IList<MapPoint> points;

        public PolyLine(Color color, Color fillColor, int weight, bool geodesic = true, bool encodePoints = true)
        {
            LineColor = color;
            FillColor = fillColor;
            Weight = weight;
            Geodesic = geodesic;
            encode = encodePoints;
            points = new List<MapPoint>();
        }

        public void AddPoint(double latitude, double longitude)
        {
            if (latitude < -90 || latitude > 90) throw new ArgumentException("Latitude must be between -90 and 90 degreed", "latitude");
            if (longitude < -180 || longitude > 180) throw new ArgumentException("Longitude must be between -180 and 180 degrees", "longitude");

            points.Add(new MapPoint(latitude, longitude));
        }

        public string GetPoints()
        {
            if (encode)
                return "enc:" + EncodePolyline();

            var sb = new StringBuilder();

            foreach (var item in points)
            {
                sb.Append($"{item.Latitude:00.000000},{item.Longitude:#00.000000}|");
            }

            return sb.ToString().TrimEnd('|');
        }


        private string EncodePolyline()
        {
            var sb = new StringBuilder();

            int lastLat = 0;
            int lastLng = 0;

            foreach (var point in points)
            {
                int lat = (int)Math.Round(point.Latitude * 1E5);
                int lng = (int)Math.Round(point.Longitude * 1E5);
                Encode(sb, lat - lastLat);
                Encode(sb, lng - lastLng);
                lastLat = lat;
                lastLng = lng;
            }

            return sb.ToString();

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
    }
}
