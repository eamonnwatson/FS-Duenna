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
    class WeatherDataBuilder : IExpectWeatherWinds, IExpectWeatherClouds, IExpectWeatherTemperature, IExpectWeatherPressure, IWeatherDataBuilder
    {
        private WeatherData weather;

        private WeatherDataBuilder() { weather = new WeatherData(); }

        public static IExpectWeatherWinds Initialize()
        {
            return new WeatherDataBuilder();
        }

        public IExpectWeatherTemperature AddClouds(uint cloudCover, CloudOkta okta, Altitude cloudbase, Distance visibility, Altitude groundAlt)
        {
            weather.CloudCover = cloudCover;
            weather.CloudCoverOkta = okta;
            weather.CloudBase = cloudbase;
            weather.Visibility = visibility;
            weather.GroundAlt = groundAlt;
            return this;
        }

        public IWeatherDataBuilder AddPressure(Pressure pressure)
        {
            weather.CurrentPressure = pressure;
            return this;
        }

        public IExpectWeatherPressure AddTemperature(Temperature oat, Temperature dewpoint)
        {
            weather.OAT = oat;
            weather.DewPoint = dewpoint;
            return this;
        }

        public IExpectWeatherClouds AddWinds(Velocity windSpeed, double windDirection, double sfcTurb, Velocity sfcGusts, Velocity headwind)
        {
            weather.WindSpeed = windSpeed;
            weather.WindDirection = windDirection;
            weather.SurfaceTurbulence = sfcTurb;
            weather.SurfaceGusts = sfcGusts;
            weather.Headwind = headwind;
            return this;
        }

        public WeatherData Build()
        {
            return weather;
        }
    }
}
