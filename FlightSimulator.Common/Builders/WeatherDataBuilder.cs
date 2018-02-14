using EW.FlightSimulator.Common.Builders.Interface;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Enums;
using EW.FlightSimulator.Common.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Builders
{
    class WeatherDataBuilder : IWeatherWindsHolder, IWeatherCloudsHolder, IWeatherTemperatureHolder, IWeatherPressureHolder, IWeatherDataBuilder
    {
        private WeatherData weather;

        private WeatherDataBuilder() { weather = new WeatherData(); }

        public static IWeatherWindsHolder Initialize()
        {
            return new WeatherDataBuilder();
        }

        public IWeatherTemperatureHolder AddClouds(uint cloudCover, CloudOkta okta, Altitude cloudbase, Distance visibility)
        {
            weather.CloudCover = cloudCover;
            weather.CloudCoverOkta = okta;
            weather.CloudBase = cloudbase;
            weather.Visibility = visibility;
            return this;
        }

        public IWeatherDataBuilder AddPressure(Pressure pressure)
        {
            weather.CurrentPressure = pressure;
            return this;
        }

        public IWeatherPressureHolder AddTemperature(Temperature oat, Temperature dewpoint)
        {
            weather.OAT = oat;
            weather.DewPoint = dewpoint;
            return this;
        }

        public IWeatherCloudsHolder AddWinds(Velocity windSpeed, double windDirection, double sfcTurb, Velocity sfcGusts)
        {
            weather.WindSpeed = windSpeed;
            weather.WindDirection = windDirection;
            weather.SurfaceTurbulence = sfcTurb;
            weather.SurfaceGusts = sfcGusts;
            return this;
        }

        public WeatherData Build()
        {
            return weather;
        }
    }
}
