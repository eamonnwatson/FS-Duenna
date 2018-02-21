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
    interface IExpectWeatherWinds
    {
        IExpectWeatherClouds AddWinds(Velocity windSpeed, double windDirection, double sfcTurb, Velocity sfcGusts, Velocity headwind);
    }

    interface IExpectWeatherClouds
    {
        IExpectWeatherTemperature AddClouds(uint cloudCover, CloudOkta okta, Altitude cloudbase, Distance visibility, Altitude groundAlt);
    }

    interface IExpectWeatherTemperature
    {
        IExpectWeatherPressure AddTemperature(Temperature oat, Temperature dewpoint);
    }

    interface IExpectWeatherPressure
    {
        IWeatherDataBuilder AddPressure(Pressure pressure);
    }

    interface IWeatherDataBuilder
    {
        WeatherData Build();
    }
}
