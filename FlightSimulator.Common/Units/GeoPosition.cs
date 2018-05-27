using EW.FlightSimulator.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Units
{

    public struct GeoPosition : IEquatable<GeoPosition>
    {
        public Latitude Lat { get; }
        public Longitude Long { get; }

        private const double EARTH_RADIUS_NM = 3440.06479482;

        public GeoPosition(Latitude latitude, Longitude longitude)
        {
            Lat = latitude;
            Long = longitude;
        }

        public override string ToString() 
            => Lat.ToString() + ", " + Long.ToString();

        public string ToString(bool hemisphereAsText, string detailLevel, short decimalPlaces)
            => Lat.ToString(hemisphereAsText, detailLevel, decimalPlaces) + ", " + Long.ToString(hemisphereAsText, detailLevel, decimalPlaces);

        public Distance DistanceTo(GeoPosition target)
        {
            var dLat = (target.Lat.DecimalDegrees - Lat.DecimalDegrees).ToRadians();
            var dLong = (target.Long.DecimalDegrees - Long.DecimalDegrees).ToRadians();

            var a = Math.Pow(Math.Sin(dLat / 2), 2) +
                    Math.Cos(Lat.DecimalDegrees.ToRadians()) * Math.Cos(target.Lat.DecimalDegrees.ToRadians()) *
                    Math.Pow(Math.Sin(dLong / 2), 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

            return Distance.FromNauticalMiles(EARTH_RADIUS_NM * c);
        }

        public double BearingTo(GeoPosition target)
        {

            var lat1 = Lat.RadiansDegrees;
            var long1 = Long.RadiansDegrees;
            var lat2 = target.Lat.RadiansDegrees;
            var long2 = target.Long.RadiansDegrees;

            var deltaLong = long2 - long1;

            var y = Math.Sin(deltaLong) * Math.Cos(lat2);
            var x = Math.Cos(lat1) * Math.Sin(lat2) - Math.Sin(lat1) * Math.Cos(lat2) * Math.Cos(deltaLong);
            var bearing = Math.Atan2(y, x).ToDegrees();

            return bearing < 0 ? bearing + 360 : bearing;

        }

        public Cardinal DirectionFrom(GeoPosition target)
        {
            var bearing = BearingTo(target);

            if (bearing < 11.25) { return Cardinal.S; }
            else if (bearing < 33.75) { return Cardinal.SSW; }
            else if (bearing < 56.25) { return Cardinal.SW; }
            else if (bearing < 78.75) { return Cardinal.WSW; }
            else if (bearing < 101.25) { return Cardinal.W; }
            else if (bearing < 123.75) { return Cardinal.WNW; }
            else if (bearing < 146.25) { return Cardinal.NW; }
            else if (bearing < 168.75) { return Cardinal.NNW; }
            else if (bearing < 191.25) { return Cardinal.N; }
            else if (bearing < 213.75) { return Cardinal.NNE; }
            else if (bearing < 236.25) { return Cardinal.NE; }
            else if (bearing < 258.75) { return Cardinal.ENE; }
            else if (bearing < 281.25) { return Cardinal.E; }
            else if (bearing < 303.75) { return Cardinal.ESE; }
            else if (bearing < 326.25) { return Cardinal.SE; }
            else if (bearing < 348.75) { return Cardinal.SSE; }
            else { return Cardinal.S; }
        }

        public static bool operator ==(GeoPosition left, GeoPosition right) 
            => (ReferenceEquals(left, null) && ReferenceEquals(right, null)) ||
               (!ReferenceEquals(left, null) && left.Equals(right));

        public static bool operator !=(GeoPosition left, GeoPosition right) 
            => !(left == right);

        public override bool Equals(object obj) 
            => obj is GeoPosition && Equals((GeoPosition)obj);

        public override int GetHashCode() 
            => Lat.GetHashCode() ^ Long.GetHashCode();

        public bool Equals(GeoPosition other) 
            => other != null && Lat.Equals(other.Lat) && Long.Equals(other.Long);

        public static GeoPosition GetCentralGeoPosition(IList<GeoPosition> geoCoordinates)
        {
            if (geoCoordinates.Count == 1)
            {
                return geoCoordinates.Single();
            }

            double x = 0;
            double y = 0;
            double z = 0;

            foreach (var geoCoordinate in geoCoordinates)
            {
                var latitude = geoCoordinate.Lat.DecimalDegrees * Math.PI / 180;
                var longitude = geoCoordinate.Long.DecimalDegrees * Math.PI / 180;

                x += Math.Cos(latitude) * Math.Cos(longitude);
                y += Math.Cos(latitude) * Math.Sin(longitude);
                z += Math.Sin(latitude);
            }

            var total = geoCoordinates.Count;

            x = x / total;
            y = y / total;
            z = z / total;

            var centralLongitude = Math.Atan2(y, x);
            var centralSquareRoot = Math.Sqrt(x * x + y * y);
            var centralLatitude = Math.Atan2(z, centralSquareRoot);

            return new GeoPosition(centralLatitude * 180 / Math.PI, centralLongitude * 180 / Math.PI);
        }

    }
}
