using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Units
{
    public struct Latitude
    {
        private double _latitude;

        public const double MaxValue = 90.0;
        public const double MinValue = -90.0;

        public int Degree { get { return (int)Math.Truncate(DecimalDegrees); } }
        public int Minute { get { return (int)Math.Truncate(DecimalMinutes); } }
        public int Second { get { return (int)Math.Truncate(DecimalSeconds); } }
        public double DecimalDegrees { get { return _latitude; } }
        public double DecimalMinutes { get { return (DecimalDegrees - Math.Truncate(DecimalDegrees)) * 60.0; } }
        public double DecimalSeconds { get { return (DecimalMinutes - Math.Truncate(DecimalMinutes)) * 60.0; } }
        public double RadiansDegrees { get { return _latitude * (Math.PI / 180.0); } }

        public Latitude(long fsUnits) : this(fsUnits * 90.0 / 4.2957189152768E+16) { }
        public Latitude(int fsUnits) : this(fsUnits * 90.0 / 10001750.0) { }
        public Latitude(int degrees, double decimalMinutes) : this(degrees + decimalMinutes / 60.0) { }
        public Latitude(int degrees, int minutes, double decimalSeconds) : this(degrees + minutes / 60.0 + decimalSeconds / 3600.0) { }
        public Latitude(double decimalDegrees)
        {
            _latitude = decimalDegrees;
            while (_latitude > MaxValue || _latitude < MinValue)
            {
                if (_latitude > MaxValue)
                    _latitude = 180.0 - _latitude;
                if (_latitude < MinValue)
                    _latitude = -180.0 - _latitude;
            }
        }

        public static implicit operator Latitude(double decimalDegrees)
        {
            return new Latitude(decimalDegrees);
        }

        public override string ToString()
        {
            return ToString(true, "m", 2);
        }

        public string ToString(bool hemisphereAsText, string detailLevel, short decimalPlaces)
        {
            string output = string.Empty;
            if (hemisphereAsText)
                output += _latitude < 0.0 ? "S" : "N";
            else
                output += _latitude < 0.0 ? "-" : "";

            if (detailLevel.ToLower() == "s")
                output += Math.Abs(Degree).ToString("00") + "° " + Math.Abs(Minute).ToString("00") + "' " + Math.Abs(DecimalSeconds).ToString("00" + (DecimalDegrees > 0 ? "." + new string('0', decimalPlaces) : "")) + "\"";
            else if (detailLevel.ToLower() == "m")
                output += Math.Abs(Degree).ToString("00") + "° " + Math.Abs(DecimalMinutes).ToString("00" + (DecimalDegrees > 0 ? "." + new string('0', decimalPlaces) : "")) + "'";
            else
                output += Math.Abs(DecimalDegrees).ToString("00" + (DecimalDegrees > 0 ? "." + new string('0', decimalPlaces) : "")) + "*";
            return output;

        }

    }

}
