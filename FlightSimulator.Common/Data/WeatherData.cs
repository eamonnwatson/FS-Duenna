using EW.FlightSimulator.Common.Enums;
using EW.FlightSimulator.Common.Units;

namespace EW.FlightSimulator.Common.Data
{
    public sealed class WeatherData
    {
        public Velocity WindSpeed { get; internal set; }

        /// <summary>
        /// Current Wind Direction AT aircraft in degrees True
        /// </summary>
        public double WindDirection { get; internal set; }
        public double SurfaceTurbulence { get; internal set; }
        public Velocity SurfaceGusts { get; internal set; }
        public uint CloudCover { get; internal set; }
        public CloudOkta CloudCoverOkta { get; internal set; }
        public Altitude CloudBase { get; internal set; }
        public Temperature OAT { get; internal set; }
        public Temperature DewPoint { get; internal set; }
        public Pressure CurrentPressure { get; internal set; }
        public Distance Visibility { get; internal set; }

        internal WeatherData() { }

        public override string ToString()
        {
            return OAT.ToString();
        }
    }

}