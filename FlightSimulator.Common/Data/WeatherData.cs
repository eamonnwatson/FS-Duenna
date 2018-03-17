using EW.FlightSimulator.Common.Enums;
using EW.FlightSimulator.Common.Units;
using System;
using System.Text;

namespace EW.FlightSimulator.Common.Data
{
    public sealed class WeatherData
    {
        public Velocity WindSpeed { get; internal set; }

        /// <summary>
        /// Current Wind Direction at aircraft in degrees True
        /// </summary>
        public double WindDirection { get; internal set; }
        public double SurfaceTurbulence { get; internal set; }
        public Velocity SurfaceGusts { get; internal set; }
        public uint CloudCover { get; internal set; }
        public CloudOkta CloudCoverOkta { get; internal set; }
        public Altitude CloudBase { get; internal set; }
        public Altitude GroundAlt { get; internal set; }
        public Temperature OAT { get; internal set; }
        public Temperature DewPoint { get; internal set; }
        public Pressure CurrentPressure { get; internal set; }
        public Distance Visibility { get; internal set; }
        public Velocity Headwind { get; internal set; }

        internal WeatherData() { }

        public override string ToString()
        {
            var sb = new StringBuilder();

            sb.Append($"WIND: {WindDirection:000}@{WindSpeed.TotalKnots:#00}");
            if (SurfaceGusts.TotalKnots > 0)
                sb.Append($" GUST: {SurfaceGusts.TotalKnots:N0}");

            sb.Append($" VIS: {GetVisibility(Visibility)}");

            var cloudbase = CloudBase - GroundAlt;
            if (cloudbase.TotalFeet < 0)
                cloudbase = 0;

            sb.Append($" CLOUD: {CloudCoverOkta}{cloudbase.TotalFeet / 100:000}");
            sb.Append($" TEMP: ");
            if (OAT.Centigrade < 0)
                sb.Append("M");
            sb.Append(Math.Abs(OAT.Centigrade).ToString("00"));
            sb.Append("/");
            if (DewPoint.Centigrade < 0)
                sb.Append("M");
            sb.Append(Math.Abs(DewPoint.Centigrade).ToString("00"));

            sb.Append($" PRES: A{CurrentPressure.TotalinHG * 100:0000} / Q{CurrentPressure.TotalHectopascals:0000}");

            return sb.ToString();
        }

        private string GetVisibility(Distance visibility)
        {
            switch (visibility.TotalStatuteMiles)
            {
                case double d when visibility.TotalStatuteMiles <= 0.125:
                    return "1/8SM";
                case double d when visibility.TotalStatuteMiles <= 0.250:
                    return "1/4SM";
                case double d when visibility.TotalStatuteMiles <= 0.375:
                    return "3/8SM";
                case double d when visibility.TotalStatuteMiles <= 0.5:
                    return "1/2SM";
                case double d when visibility.TotalStatuteMiles <= 0.625:
                    return "5/8SM";
                case double d when visibility.TotalStatuteMiles <= 0.750:
                    return "3/4SM";
                case double d when visibility.TotalStatuteMiles <= 0.875:
                    return "7/8SM";
                case double d when visibility.TotalStatuteMiles >= 6:
                    return "P6SM";
                default:
                    return visibility.TotalStatuteMiles.ToString("N0") + "SM";
            }

        }
    }

}