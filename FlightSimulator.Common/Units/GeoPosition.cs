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

        public override string ToString() =>
            Lat.ToString(true, "s", 3) + ", " + Long.ToString(true, "s", 3);

        public Distance DistanceTo(GeoPosition target)
        {
            var dLat = (target.Lat.DecimalDegrees - Lat.DecimalDegrees).ToRadians();
            var dLong = (target.Long.DecimalDegrees - Long.DecimalDegrees).ToRadians();

            var a = FSMath.Pow(FSMath.Sin(dLat / 2), 2) +
                    FSMath.Cos(Lat.DecimalDegrees.ToRadians()) * FSMath.Cos(target.Lat.DecimalDegrees.ToRadians()) *
                    FSMath.Pow(FSMath.Sin(dLong / 2), 2);

            var c = 2 * FSMath.Atan2(FSMath.Sqrt(a), FSMath.Sqrt(1 - a));

            return Distance.FromNauticalMiles(EARTH_RADIUS_NM * c);
        }

        public double BearingTo(GeoPosition target)
        {

            var lat1 = Lat.RadiansDegrees;
            var long1 = Long.RadiansDegrees;
            var lat2 = target.Lat.RadiansDegrees;
            var long2 = target.Long.RadiansDegrees;

            var deltaLong = long2 - long1;

            var y = FSMath.Sin(deltaLong) * FSMath.Cos(lat2);
            var x = FSMath.Cos(lat1) * FSMath.Sin(lat2) - FSMath.Sin(lat1) * FSMath.Cos(lat2) * FSMath.Cos(deltaLong);
            var bearing = FSMath.Atan2(y, x).ToDegrees();

            return bearing < 0 ? bearing + 360 : bearing;

        }

        public Cardinal DirectionFrom(double bearing)
        {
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

        public static bool operator ==(GeoPosition left, GeoPosition right) =>
            (ReferenceEquals(left, null) && ReferenceEquals(right, null)) ||
            (!ReferenceEquals(left, null) && left.Equals(right));

        public static bool operator !=(GeoPosition left, GeoPosition right) =>
            !(left == right);

        public override bool Equals(object obj) =>
            obj is GeoPosition && Equals((GeoPosition)obj);

        public override int GetHashCode() =>
            Lat.GetHashCode() ^ Long.GetHashCode();

        public bool Equals(GeoPosition other) =>
            other != null && Lat == other.Lat && Long == other.Long;

    }
}
