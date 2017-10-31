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
        internal Color Color { get; set; }
        internal Color FillColor { get; set; }
        internal int Weight { get; set; }
        internal bool Geodesic { get; set; }
        internal bool EncodePoints { get; set; }
        internal IEnumerable<MapPoint> Points { get; set; }

        internal string EncodePolyline()
        {
            var sb = new StringBuilder();

            int lastLat = 0;
            int lastLng = 0;

            foreach (var point in Points)
            {
                int lat = (int)Math.Round(point.Latitude.DecimalDegrees * 1E5);
                int lng = (int)Math.Round(point.Longitude.DecimalDegrees * 1E5);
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
