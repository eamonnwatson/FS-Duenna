using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Units
{

    public struct Longitude :  IEquatable<Longitude>
    {
        private double longitude;

        private const double MaxValue = 180.0;
        private const double MinValue = -180.0;

        public int Degree => (int)Math.Truncate(DecimalDegrees);
        public int Minute => (int)Math.Truncate(DecimalMinutes);
        public int Second => (int)Math.Truncate(DecimalSeconds);
        public double DecimalDegrees => longitude;
        public double DecimalMinutes => (DecimalDegrees - Math.Truncate(DecimalDegrees)) * 60.0;
        public double DecimalSeconds => (DecimalMinutes - Math.Truncate(DecimalMinutes)) * 60.0;
        public double RadiansDegrees => longitude * (Math.PI / 180.0);

        public Longitude(long fsUnits) : this(fsUnits * 360.0 / 1.8446744073709552E+19) { }
        public Longitude(int fsUnits) : this(fsUnits * 360.0 / 4294967296.0) { }
        public Longitude(int degrees, double decimalMinutes) : this(degrees + decimalMinutes / 60.0) { }
        public Longitude(int degrees, int minutes, double decimalSeconds) : this(degrees + minutes / 60.0 + decimalSeconds / 3600.0) { }
        public Longitude(double decimalDegrees)
        {
            longitude = decimalDegrees;
            while (longitude > MaxValue || longitude < MinValue)
            {
                if (longitude > MaxValue)
                    longitude -= 360.0;
                if (longitude < MinValue)
                    longitude += 360.0;
            }
        }

        public static implicit operator Longitude(double decimalDegrees) 
            => new Longitude(decimalDegrees);

        public override string ToString() 
            => ToString(true, "s", 3);

        public string ToString(bool hemisphereAsText, string detailLevel, short decimalPlaces)
        {
            string output = string.Empty;
            if (hemisphereAsText)
                output += longitude < 0.0 ? "W" : "E";
            else
                output += longitude < 0.0 ? "-" : "";

            if (detailLevel.ToLower() == "s")
                output += Math.Abs(Degree).ToString("000") + "° " + Math.Abs(Minute).ToString("00") + "' " + Math.Abs(DecimalSeconds).ToString("00" + (decimalPlaces > 0 ? "." + new string('0', decimalPlaces) : "")) + "\"";
            else if (detailLevel.ToLower() == "m")
                output += Math.Abs(Degree).ToString("000") + "° " + Math.Abs(DecimalMinutes).ToString("00" + (decimalPlaces > 0 ? "." + new string('0', decimalPlaces) : "")) + "'";
            else
                output += Math.Abs(DecimalDegrees).ToString("000" + (DecimalDegrees > 0 ? "." + new string('0', decimalPlaces) : "")) + "*";
            return output;

        }

        public static bool operator ==(Longitude left, Longitude right) 
            => (ReferenceEquals(left, null) && ReferenceEquals(right, null)) ||
            (!ReferenceEquals(left, null) && left.Equals(right));

        public static bool operator !=(Longitude left, Longitude right) 
            => !(left == right);

        public override bool Equals(object obj) 
            => obj is Longitude && Equals((Longitude)obj);

        public override int GetHashCode() 
            => longitude.GetHashCode();

        public bool Equals(Longitude other) 
            => other != null && longitude == other.longitude;

    }
}
