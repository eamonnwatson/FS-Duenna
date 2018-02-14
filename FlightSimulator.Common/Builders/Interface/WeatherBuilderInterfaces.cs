using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Enums;
using EW.FlightSimulator.Common.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Builders.Interface
{
    interface IWeatherWindsHolder
    {
        IWeatherCloudsHolder AddWinds(Velocity windSpeed, double windDirection, double sfcTurb, Velocity sfcGusts);
    }

    interface IWeatherCloudsHolder
    {
        IWeatherTemperatureHolder AddClouds(uint cloudCover, CloudOkta okta, Altitude cloudbase, Distance visibility);
    }

    interface IWeatherTemperatureHolder
    {
        IWeatherPressureHolder AddTemperature(Temperature oat, Temperature dewpoint);
    }

    interface IWeatherPressureHolder
    {
        IWeatherDataBuilder AddPressure(Pressure pressure);
    }

    interface IWeatherDataBuilder
    {
        WeatherData Build();
    }
}
