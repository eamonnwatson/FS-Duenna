using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Units
{
    public struct Latitude : IEquatable<Latitude>
    {
        private double lat;

        private const double MaxValue = 90.0;
        private const double MinValue = -90.0;

        public int Degree => (int)FSMath.Truncate(DecimalDegrees); 
        public int Minute => (int)FSMath.Truncate(DecimalMinutes);
        public int Second => (int)FSMath.Truncate(DecimalSeconds); 
        public double DecimalDegrees => lat;
        public double DecimalMinutes => (DecimalDegrees - FSMath.Truncate(DecimalDegrees)) * 60.0; 
        public double DecimalSeconds => (DecimalMinutes - FSMath.Truncate(DecimalMinutes)) * 60.0; 
        public double RadiansDegrees => lat * (FSMath.PI / 180.0);

        public Latitude(long fsUnits) : this(fsUnits * 90.0 / 4.2957189152768E+16) { }
        public Latitude(int fsUnits) : this(fsUnits * 90.0 / 10001750.0) { }
        public Latitude(int degrees, double decimalMinutes) : this(degrees + decimalMinutes / 60.0) { }
        public Latitude(int degrees, int minutes, double decimalSeconds) : this(degrees + minutes / 60.0 + decimalSeconds / 3600.0) { }
        public Latitude(double decimalDegrees)
        {
            lat = decimalDegrees;
            while (lat > MaxValue || lat < MinValue)
            {
                if (lat > MaxValue)
                    lat = 180.0 - lat;
                if (lat < MinValue)
                    lat = -180.0 - lat;
            }
        }

        public static implicit operator Latitude(double decimalDegrees) =>
            new Latitude(decimalDegrees);

        public override string ToString() =>
            ToString(true, "m", 2);

        public string ToString(bool hemisphereAsText, string detailLevel, short decimalPlaces)
        {
            string output = string.Empty;
            if (hemisphereAsText)
                output += lat < 0.0 ? "S" : "N";
            else
                output += lat < 0.0 ? "-" : "";

            if (detailLevel.ToLower() == "s")
                output += FSMath.Abs(Degree).ToString("00") + "° " + FSMath.Abs(Minute).ToString("00") + "' " + FSMath.Abs(DecimalSeconds).ToString("00" + (decimalPlaces > 0 ? "." + new string('0', decimalPlaces) : "")) + "\"";
            else if (detailLevel.ToLower() == "m")
                output += FSMath.Abs(Degree).ToString("00") + "° " + FSMath.Abs(DecimalMinutes).ToString("00" + (decimalPlaces > 0 ? "." + new string('0', decimalPlaces) : "")) + "'";
            else
                output += FSMath.Abs(DecimalDegrees).ToString("00" + (DecimalDegrees > 0 ? "." + new string('0', decimalPlaces) : "")) + "*";
            return output;
        }

        public static bool operator ==(Latitude left, Latitude right) =>
            (ReferenceEquals(left, null) && ReferenceEquals(right, null)) ||
            (!ReferenceEquals(left, null) && left.Equals(right));

        public static bool operator !=(Latitude left, Latitude right) =>
            !(left == right);

        public override bool Equals(object obj) =>
            obj is Latitude && Equals((Latitude)obj);

        public override int GetHashCode() =>
            lat.GetHashCode();

        public bool Equals(Latitude other) =>
            other != null && lat == other.lat;
    }
}
