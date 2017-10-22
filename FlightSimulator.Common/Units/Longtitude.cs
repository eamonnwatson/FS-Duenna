using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Units
{
    public struct Longitude
    {
        private double _longitude;

        public const double MaxValue = 180.0;
        public const double MinValue = -180.0;

        public int Degree { get { return (int)Math.Truncate(DecimalDegrees); } }
        public int Minute { get { return (int)Math.Truncate(DecimalMinutes); } }
        public int Second { get { return (int)Math.Truncate(DecimalSeconds); } }
        public double DecimalDegrees { get { return _longitude; } }
        public double DecimalMinutes { get { return (DecimalDegrees - Math.Truncate(DecimalDegrees)) * 60.0; } }
        public double DecimalSeconds { get { return (DecimalMinutes - Math.Truncate(DecimalMinutes)) * 60.0; } }
        public double RadiansDegrees { get { return _longitude * (Math.PI / 180.0); } }

        public Longitude(long fsUnits) : this(fsUnits * 360.0 / 1.8446744073709552E+19) { }
        public Longitude(int fsUnits) : this(fsUnits * 360.0 / 4294967296.0) { }
        public Longitude(int degrees, double decimalMinutes) : this(degrees + decimalMinutes / 60.0) { }
        public Longitude(int degrees, int minutes, double decimalSeconds) : this(degrees + minutes / 60.0 + decimalSeconds / 3600.0) { }
        public Longitude(double decimalDegrees)
        {
            _longitude = decimalDegrees;
            while (_longitude > MaxValue || _longitude < MinValue)
            {
                if (_longitude > MaxValue)
                    _longitude -= 360.0;
                if (_longitude < MinValue)
                    _longitude += 360.0;
            }
        }

        public static implicit operator Longitude(double decimalDegrees)
        {
            return new Longitude(decimalDegrees);
        }

        public override string ToString()
        {
            return ToString(true, "m", 2);
        }

        public string ToString(bool hemisphereAsText, string detailLevel, short decimalPlaces)
        {
            string output = string.Empty;
            if (hemisphereAsText)
                output += _longitude < 0.0 ? "W" : "E";
            else
                output += _longitude < 0.0 ? "-" : "";

            if (detailLevel.ToLower() == "s")
                output += Math.Abs(Degree).ToString("000") + "° " + Math.Abs(Minute).ToString("00") + "' " + Math.Abs(DecimalSeconds).ToString("00" + (DecimalDegrees > 0 ? "." + new string('0', decimalPlaces) : "")) + "\"";
            else if (detailLevel.ToLower() == "m")
                output += Math.Abs(Degree).ToString("000") + "° " + Math.Abs(DecimalMinutes).ToString("00" + (DecimalDegrees > 0 ? "." + new string('0', decimalPlaces) : "")) + "'";
            else
                output += Math.Abs(DecimalDegrees).ToString("000" + (DecimalDegrees > 0 ? "." + new string('0', decimalPlaces) : "")) + "*";
            return output;

        }
    }
}
