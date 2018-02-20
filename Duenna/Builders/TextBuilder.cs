using EW.Duenna.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna.Builders
{
    class TextBuilder : ITextBuilder, IExpectTextBuilder
    {
        private Baton batonData;

        private TextBuilder() { }

        public static ITextBuilder Initialize()
        {
            return new TextBuilder();
        }

        public IExpectTextBuilder AddBatonData(Baton batondata)
        {
            batonData = batondata;
            return this;
        }

        public string Build()
        {
            var sb = new StringBuilder();

            sb.AppendLine($"Flight Log -- from FS-Duenna v");
            sb.AppendLine("-----------------------------------------------------------");
            sb.AppendLine("Please do not change anything below this line.");
            sb.AppendLine("[CERTIFY]");
            sb.AppendLine("Simulation:");
            sb.AppendLine($"  FSUIPC Version :           {batonData.FlightSimulator.FSUIPCVersion}");
            sb.AppendLine($"  FSUIPC Client Version :    {batonData.FlightSimulator.FSUIPCClientVersion}");
            sb.AppendLine($"  AirportFinder Version :    {batonData.FlightSimulator.AirportFinderVersion}");
            sb.AppendLine($"  Airport Database :         {batonData.FlightSimulator.AirportDatabaseVersion}");
            sb.AppendLine($"  Flight Simulator :         {batonData.FlightSimulator.FlightSimulator.Name}");
            sb.AppendLine($"  Simulator Version # :      {batonData.FlightSimulator.FSEXEVersion}");
            sb.AppendLine($"  Simulator Location :       {batonData.FlightSimulator.FSLocation}");
            sb.AppendLine($"  CFG File Location :        {batonData.FlightSimulator.CFGLocation}");
            sb.AppendLine($"  CFG File Last Updated :    {batonData.FlightSimulator.CFGLastUpdated.ToLongString()} UTC");
            sb.AppendLine($"  CFG File Size :            {batonData.FlightSimulator.CFGFileSize:N0} bytes");
            sb.AppendLine();
            sb.AppendLine(batonData.FlightSimulator.CFGMessage);
            sb.AppendLine();

            sb.AppendLine("Aircraft: (Captured at Takeoff)");
            sb.AppendLine($"  Aircraft :                 {batonData.Aircraft.Name} ({batonData.Aircraft.EngineCount} {batonData.Aircraft.EngineType})");
            sb.AppendLine($"  Aircraft CFG File :        {batonData.Aircraft.AircraftConfig.ConfigFile.FullName}");
            sb.AppendLine($"  Aircraft CFG Last Update : {batonData.Aircraft.AircraftConfig.ConfigFile.LastWriteTimeUtc.ToLongString()} UTC");
            sb.AppendLine($"  Aircraft CFG Size :        {batonData.Aircraft.AircraftConfig.ConfigFile.Length:N0} bytes");
            sb.AppendLine($"  ATC Type / Model :         {batonData.Aircraft.AircraftConfig.Configurations["Type Name"]} / {batonData.Aircraft.AircraftConfig.Configurations["Model Name"]}");
            sb.AppendLine($"  Airfile :                  {batonData.Aircraft.AircraftConfig.AirFile.Name} - {batonData.Aircraft.AircraftConfig.AirFile.LastWriteTimeUtc.ToLongString()} UTC - {batonData.Aircraft.AircraftConfig.AirFile.Length:N0} bytes");
            sb.AppendLine($"  Airfile HASH :             {batonData.Aircraft.AircraftConfig.AirFileHash}");
            sb.AppendLine($"  Aircraft - Reference :     Vne={batonData.Aircraft.AircraftConfig.Configurations["Max IAS"]}KIAS, VCruise={batonData.Aircraft.AircraftConfig.Configurations["Cruise Speed"]}KTAS, Mmo=M{batonData.Aircraft.AircraftConfig.Configurations["Max Mach"]}, Empty weight={batonData.Aircraft.AircraftConfig.Configurations["Empty Weight"]} lbs, ffs={batonData.Aircraft.AircraftConfig.Configurations["Fuel Flow Scalar"]}, ps={batonData.Aircraft.AircraftConfig.Configurations["Power Scalar"]}, ts={batonData.Aircraft.AircraftConfig.Configurations["Thrust Scalar"]}, mdmp={batonData.Aircraft.AircraftConfig.Configurations["Max Design MP"]}");
            sb.AppendLine($"  Autopilot / Autothrottle : {(batonData.Aircraft.AircraftConfig.Configurations["Autopilot Avail"].Trim() == "1" ? "Yes" : "No")} / {(batonData.Aircraft.AircraftConfig.Configurations["Autothrottle Avail"].Trim() == "1" ? "Yes" : "No")}");
            sb.AppendLine("");
            
            sb.AppendLine("Takeoff:");
            sb.AppendLine($"  System Time UTC :          {OutputDateTime(batonData.StartLocation.InternetDateTime, batonData.StartLocation.SystemDateTime)}");
            sb.AppendLine($"  FS Time UTC :              {batonData.StartLocation.FSUTCTime.ToLongString()} UTC");
            sb.AppendLine($"  FS Time Local :            {batonData.StartLocation.FSLocalTime.ToLongString()} UTC");
            sb.AppendLine($"  Aircraft gross weight :    {batonData.StartLocation.GrossWeight.TotalKilograms:N1} kgs / {batonData.StartLocation.GrossWeight.TotalPounds:N1} lbs");
            sb.AppendLine($"  Fuel weight :              {batonData.StartLocation.FuelWeight.TotalKilograms:N1} kgs / {batonData.StartLocation.FuelWeight.TotalPounds:N1} lbs");
            sb.AppendLine($"  Location :                 {batonData.StartLocation.Position.ToString().Replace(Convert.ToChar("°"), Convert.ToChar("*"))}");
            sb.AppendLine($"  Airport :                  {batonData.StartLocation.Airport.ICAO} ({batonData.StartLocation.Airport.AirportName}) - {batonData.StartLocation.AirportDistance.TotalNauticalMiles:N1} nm");
            sb.AppendLine($"  Weather :                  {batonData.StartLocation.Weather}");
            sb.AppendLine("");

            sb.AppendLine("Enroute:");
            sb.AppendLine($"  Max Groundspeed :          {batonData.EnrouteData.MaxGS.TotalKnots:N1} kts");
            sb.AppendLine($"  Max IAS :                  {batonData.EnrouteData.MaxIAS.TotalKnots:N1} kts");
            sb.AppendLine($"  Max Altitude :             {batonData.EnrouteData.MaxAlt.TotalFeet:N1} ft");
            sb.AppendLine($"  Max Mach :                 M{batonData.EnrouteData.MaxMach.TotalMACH:N3}");
            sb.AppendLine($"  Avg Groundspeed :          {batonData.EnrouteData.AvgGS.TotalKnots:N1} kts");
            sb.AppendLine($"  Avg IAS :                  {batonData.EnrouteData.AvgIAS.TotalKnots:N1} kts");
            sb.AppendLine($"  Avg Altitude :             {batonData.EnrouteData.AvgAlt.TotalFeet:N1} ft");
            sb.AppendLine($"  Avg Altitude AGL :         {batonData.EnrouteData.AvgAltAGL.TotalFeet:N1} ft");
            sb.AppendLine($"  Avg Head / Tailwind :      {batonData.EnrouteData.AvgHW.TotalKnots:N1} kts");
            sb.AppendLine($"  Roll count / Time :        {batonData.EnrouteData.InvertedCount:N0} / {batonData.EnrouteData.InvertedTime:hh\\:mm\\:ss}");
            sb.AppendLine($"  Overspeed Count / Time :   {batonData.EnrouteData.OverspeedCount:N0} / {batonData.EnrouteData.OverspeedTime:hh\\:mm\\:ss}");
            sb.AppendLine($"  Flight aborted :           {(batonData.Aborted ? "YES" : "NO")}");
            sb.AppendLine($"  Error count :              {batonData.Errors.Count:N0} Error(s)");
            sb.AppendLine("");

            sb.AppendLine("Landing:");
            sb.AppendLine($"  System Time UTC :          {OutputDateTime(batonData.EndLocation.InternetDateTime, batonData.EndLocation.SystemDateTime)}");
            sb.AppendLine($"  FS Time UTC :              {batonData.EndLocation.FSUTCTime.ToLongString()} UTC");
            sb.AppendLine($"  FS Time Local :            {batonData.EndLocation.FSLocalTime.ToLongString()} UTC");
            sb.AppendLine($"  Aircraft gross weight :    {batonData.EndLocation.GrossWeight.TotalKilograms:N1} kgs / {batonData.EndLocation.GrossWeight.TotalPounds:N1} lbs");
            sb.AppendLine($"  Fuel weight :              {batonData.EndLocation.FuelWeight.TotalKilograms:N1} kgs / {batonData.EndLocation.FuelWeight.TotalPounds:N1} lbs");
            sb.AppendLine($"  Location :                 {batonData.EndLocation.Position.ToString().Replace(Convert.ToChar("°"), Convert.ToChar("*"))}");
            sb.AppendLine($"  Airport :                  {batonData.EndLocation.Airport.ICAO} ({batonData.EndLocation.Airport.AirportName}) - {batonData.EndLocation.AirportDistance.TotalNauticalMiles:N1} nm");
            sb.AppendLine($"  Weather :                  {batonData.EndLocation.Weather}");
            sb.AppendLine("");

            sb.AppendLine("Summary:");
            sb.AppendLine($"  Baton Auto Pickup :        {(batonData.AutoBaton ? "YES" : "NO")}");
            sb.AppendLine($"  Autopilot Disabled :       {(batonData.DisableAP ? "YES" : "NO")}");
            sb.AppendLine($"  Direct Distance :          {batonData.StartLocation.Airport.Position.DistanceTo(batonData.EndLocation.Airport.Position).TotalNauticalMiles:N1} nm");
            sb.AppendLine($"  Flight Distance :          {batonData.EnrouteData.FlightDistance.TotalNauticalMiles:N1} nm");
            sb.AppendLine($"  Flight Time :              {batonData.EnrouteData.FlightTime:hh\\:mm\\:ss}");
            sb.AppendLine($"  Baton Time :               {batonData.GetBatonTime("hh\\:mm\\:ss")}");
            sb.AppendLine("");

            sb.Append("  VALID :                    ");

            if (batonData.Crashed)
                sb.AppendLine("CRASHED");
            else if (batonData.Aborted)
                sb.AppendLine("ABORTED");
            else
                sb.AppendLine(batonData.FlightStatus.ToString());

            sb.AppendLine($"  Validation ID :            {batonData.GetValidationID()}");
            sb.AppendLine("");

            sb.AppendLine("Errors:");

            if (batonData.Errors.Count == 0)
                sb.AppendLine("  NO ERRORS");
            else
            {
                sb.AppendLine("Date / Time(UTC); Latitude; Longitude; Altitude; GS : ERROR");

                foreach (var item in batonData.Errors)
                {
                    sb.AppendLine($"{item.ErrorDateTime.ToLongString()}; {item.FlightPoint.Position.Lat}; {item.FlightPoint.Position.Long}; " +
                        $"{item.FlightPoint.GS.TotalKnots:N1} : {item.ErrorMessage}");
                }
            }

            sb.AppendLine("");

            sb.AppendLine("Flight-Points:");
            sb.AppendLine("Date / Time(UTC); Latitude; Longitude; Altitude; VS; GS; TAS; IAS; Mach; Fuel(lbs); Wind Direction; Wind Speed; Pitch; Bank; OnGround;");

            foreach (var item in batonData.FlightPoints)
            {
                sb.AppendLine($"{item.PointDateTime.ToLongString()}; {item.Position.Lat}; {item.Position.Long}; {item.Altitude.TotalFeet:N1}; {item.VS.TotalFPM:N1}; " +
                    $"{item.GS.TotalKnots:N1}; {item.TAS.TotalKnots:N1}; {item.IAS.TotalKnots:N1}; {item.Mach.TotalMACH:N3}; {item.Fuel.TotalPounds:N1}; " +
                    $"{item.WindDirection:N0}; {item.WindSpeed.TotalKnots:N1}; {item.Pitch:N1}; {item.Bank:N1}; {item.OnGround}");
            }
            
            if (batonData.Crashed)
            {
                sb.AppendLine("");
                sb.AppendLine("CRASHED-POINTS:");
                sb.AppendLine("Date / Time(UTC); Latitude; Longitude; Altitude; VS; GS; TAS; IAS; Mach; Fuel(lbs); Wind Direction; Wind Speed; Pitch; Bank; OnGround;");

                foreach (var item in batonData.LastPoints)
                {
                    sb.AppendLine($"{item.PointDateTime.ToLongString()}; {item.Position.Lat}; {item.Position.Long}; {item.Altitude.TotalFeet:N1}; {item.VS.TotalFPM:N1}; " +
                        $"{item.GS.TotalKnots:N1}; {item.TAS.TotalKnots:N1}; {item.IAS.TotalKnots:N1}; {item.Mach.TotalMACH:N3}; {item.Fuel.TotalPounds:N1}; " +
                        $"{item.WindDirection:N0}; {item.WindSpeed.TotalKnots:N1}; {item.Pitch:N1}; {item.Bank:N1}; {item.OnGround}");
                }
            }

            sb.Append("[/CERTIFY][CERTIFY-ID]");

            var certifyText = sb.ToString().Substring(sb.ToString().IndexOf("[CERTIFY]") + 9);
            certifyText = certifyText.Substring(0, certifyText.IndexOf("[/CERTIFY]"));

            using (var sha1 = SHA1.Create())
            {
                sb.Append(BitConverter.ToString(sha1.ComputeHash(Encoding.UTF8.GetBytes(certifyText))).Replace("-", "").ToLower());
            }

            sb.AppendLine("[/CERTIFY-ID]");

            sb.AppendLine("");
            sb.AppendLine("Validation-Files:");
            sb.AppendLine("(just copy the above path+files into your forum-attachment field.)");
            sb.AppendLine("");
            sb.AppendLine($"This file was created on {DateTime.UtcNow.ToLongString()} UTC");
            sb.AppendLine($"Created by FS-Duenna - V Copyright (c) 2015-{DateTime.UtcNow.Year} Eamonn Watson. All Rights Reserved. http://fsduenna.software");
            sb.AppendLine("Original Duenna Written by Johannes Mueller - http://johannesmueller.com/fs/web/duenna/");
            sb.AppendLine("");
            sb.AppendLine("Uses the FSUIPC Client DLL for .NET by Paul Henty");
            sb.AppendLine("FSUIPC is Copyright (c) Pete Dowson");
            sb.AppendLine("http://www.schiratti.com/dowson.html");

            return sb.ToString();
        }

        private string OutputDateTime(InternetDateTime iDateTime, DateTime sDateTime)
        {
            if (iDateTime.Type == InternetDateTime.DateTimeType.SYSTEM)
                return iDateTime.NetDateTime.ToLongString() + " UTC (SYSTEM)";

            var timeDiff = sDateTime - iDateTime.NetDateTime;


            var sb = new StringBuilder();
            sb.Append(iDateTime.NetDateTime.ToLongString());
            sb.Append(" UTC (INTERNET) : SYSTEM ");
            sb.AppendFormat("{0:N0}", timeDiff.TotalSeconds);
            sb.Append(" SECONDS");

            return sb.ToString();

        }


    }
}
