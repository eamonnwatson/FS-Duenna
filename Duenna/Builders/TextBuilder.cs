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
        private Baton baton;

        private TextBuilder() { }

        public static ITextBuilder Initialize()
        {
            return new TextBuilder();
        }

        public IExpectTextBuilder AddBatonData(Baton batondata)
        {
            baton = batondata;
            return this;
        }

        public string Build()
        {
            var sb = new StringBuilder();

            sb.AppendLine($"Flight Log -- from FS-Duenna v" + baton.DuennaVersion.ToString());
            sb.AppendLine("-----------------------------------------------------------");
            sb.AppendLine("Please do not change anything below this line.");
            sb.AppendLine("[CERTIFY]");
            sb.AppendLine("Simulation:");
            sb.AppendLine($"  FSUIPC Version :           {baton.FlightSimulator.FSUIPCVersion}");
            sb.AppendLine($"  FSUIPC Client Version :    {baton.FlightSimulator.FSUIPCClientVersion}");
            sb.AppendLine($"  AirportFinder Version :    {baton.FlightSimulator.AirportFinderVersion}");
            sb.AppendLine($"  Airport Database :         {baton.FlightSimulator.AirportDatabaseVersion}");
            sb.AppendLine($"  Flight Simulator :         {baton.FlightSimulator.FlightSimulator.Name}");
            sb.AppendLine($"  Simulator Version # :      {baton.FlightSimulator.FSEXEVersion}");
            sb.AppendLine($"  Simulator Location :       {baton.FlightSimulator.FSLocation}");
            sb.AppendLine($"  CFG File Location :        {baton.FlightSimulator.CFGLocation}");
            sb.AppendLine($"  CFG File Last Updated :    {baton.FlightSimulator.CFGLastUpdated.ToLongString()} UTC");
            sb.AppendLine($"  CFG File Size :            {baton.FlightSimulator.CFGFileSize:N0} bytes");
            sb.AppendLine();
            foreach (var item in baton.FlightSimulator.CFGMessages)
            {
                sb.AppendLine($"  {(item.Item + " :"),-27}{item.Value} [{(item.IsValid ? "OK" : "NOT OK - SHOUULD BE " + item.ExpectedValue)}]");
            }
            sb.AppendLine();

            sb.AppendLine("Aircraft: (Captured at Takeoff)");
            sb.AppendLine($"  Aircraft :                 {baton.Aircraft.Name} ({baton.Aircraft.EngineCount} {baton.Aircraft.EngineType})");
            sb.AppendLine($"  Aircraft CFG File :        {baton.Aircraft.AircraftConfig.ConfigFile.FullName}");
            sb.AppendLine($"  Aircraft CFG Last Update : {baton.Aircraft.AircraftConfig.ConfigFile.LastWriteTimeUtc.ToLongString()} UTC");
            sb.AppendLine($"  Aircraft CFG Size :        {baton.Aircraft.AircraftConfig.ConfigFile.Length:N0} bytes");
            sb.AppendLine($"  ATC Type / Model :         {baton.Aircraft.AircraftConfig.Configurations["Type Name"]} / {baton.Aircraft.AircraftConfig.Configurations["Model Name"]}");
            sb.AppendLine($"  Airfile :                  {baton.Aircraft.AircraftConfig.AirFile.Name} - {baton.Aircraft.AircraftConfig.AirFile.LastWriteTimeUtc.ToLongString()} UTC - {baton.Aircraft.AircraftConfig.AirFile.Length:N0} bytes");
            sb.AppendLine($"  Airfile HASH :             {baton.Aircraft.AircraftConfig.AirFileHash}");
            sb.AppendLine($"  Aircraft - Reference :     Vne={baton.Aircraft.AircraftConfig.Configurations["Max IAS"]}KIAS, VCruise={baton.Aircraft.AircraftConfig.Configurations["Cruise Speed"]}KTAS, Mmo=M{baton.Aircraft.AircraftConfig.Configurations["Max Mach"]}, Empty weight={baton.Aircraft.AircraftConfig.Configurations["Empty Weight"]} lbs, ffs={baton.Aircraft.AircraftConfig.Configurations["Fuel Flow Scalar"]}, ps={baton.Aircraft.AircraftConfig.Configurations["Power Scalar"]}, ts={baton.Aircraft.AircraftConfig.Configurations["Thrust Scalar"]}, mdmp={baton.Aircraft.AircraftConfig.Configurations["Max Design MP"]}");
            sb.AppendLine($"  Autopilot / Autothrottle : {(baton.Aircraft.AircraftConfig.Configurations["Autopilot Avail"].Trim() == "1" ? "Yes" : "No")} / {(baton.Aircraft.AircraftConfig.Configurations["Autothrottle Avail"].Trim() == "1" ? "Yes" : "No")}");
            sb.AppendLine("");
            
            sb.AppendLine("Takeoff:");
            sb.AppendLine($"  System Time UTC :          {OutputDateTime(baton.StartLocation.InternetDateTime, baton.StartLocation.SystemDateTime)}");
            sb.AppendLine($"  FS Time UTC :              {baton.StartLocation.FSUTCTime.ToLongString()} UTC");
            sb.AppendLine($"  FS Time Local :            {baton.StartLocation.FSLocalTime.ToLongString()} UTC");
            sb.AppendLine($"  Aircraft gross weight :    {baton.StartLocation.GrossWeight.TotalKilograms:N1} kgs / {baton.StartLocation.GrossWeight.TotalPounds:N1} lbs");
            sb.AppendLine($"  Fuel weight :              {baton.StartLocation.FuelWeight.TotalKilograms:N1} kgs / {baton.StartLocation.FuelWeight.TotalPounds:N1} lbs");
            sb.AppendLine($"  Location :                 {baton.StartLocation.Position.ToString().Replace(Convert.ToChar("°"), Convert.ToChar("*"))}");
            sb.AppendLine($"  Airport :                  {baton.StartLocation.Airport.ICAO} ({baton.StartLocation.Airport.AirportName}) - {baton.StartLocation.AirportDistance.TotalNauticalMiles:N1} nm");
            sb.AppendLine($"  Weather :                  {baton.StartLocation.Weather}");
            sb.AppendLine("");

            sb.AppendLine("Enroute:");
            sb.AppendLine($"  Max Groundspeed :          {baton.EnrouteData.MaxGS.TotalKnots:N1} kts");
            sb.AppendLine($"  Max IAS :                  {baton.EnrouteData.MaxIAS.TotalKnots:N1} kts");
            sb.AppendLine($"  Max Altitude :             {baton.EnrouteData.MaxAlt.TotalFeet:N1} ft");
            sb.AppendLine($"  Max Mach :                 M{baton.EnrouteData.MaxMach.TotalMACH:N3}");
            sb.AppendLine($"  Avg Groundspeed :          {baton.EnrouteData.AvgGS.TotalKnots:N1} kts");
            sb.AppendLine($"  Avg IAS :                  {baton.EnrouteData.AvgIAS.TotalKnots:N1} kts");
            sb.AppendLine($"  Avg Altitude :             {baton.EnrouteData.AvgAlt.TotalFeet:N1} ft");
            sb.AppendLine($"  Avg Altitude AGL :         {baton.EnrouteData.AvgAltAGL.TotalFeet:N1} ft");
            sb.AppendLine($"  Avg Head / Tailwind :      {baton.EnrouteData.AvgHW.TotalKnots:N1} kts");
            sb.AppendLine($"  Roll count / Time :        {baton.EnrouteData.InvertedCount:N0} / {baton.EnrouteData.InvertedTime:hh\\:mm\\:ss}");
            sb.AppendLine($"  Overspeed Count / Time :   {baton.EnrouteData.OverspeedCount:N0} / {baton.EnrouteData.OverspeedTime:hh\\:mm\\:ss}");
            sb.AppendLine($"  Mach Time :                {baton.EnrouteData.MachTime:hh\\:mm\\:ss}");
            sb.AppendLine($"  Flight aborted :           {(baton.Aborted ? "YES" : "NO")}");
            sb.AppendLine($"  Error count :              {baton.Errors.Count:N0} Error(s)");
            sb.AppendLine("");

            sb.AppendLine("Landing:");
            sb.AppendLine($"  System Time UTC :          {OutputDateTime(baton.EndLocation.InternetDateTime, baton.EndLocation.SystemDateTime)}");
            sb.AppendLine($"  FS Time UTC :              {baton.EndLocation.FSUTCTime.ToLongString()} UTC");
            sb.AppendLine($"  FS Time Local :            {baton.EndLocation.FSLocalTime.ToLongString()} UTC");
            sb.AppendLine($"  Aircraft gross weight :    {baton.EndLocation.GrossWeight.TotalKilograms:N1} kgs / {baton.EndLocation.GrossWeight.TotalPounds:N1} lbs");
            sb.AppendLine($"  Fuel weight :              {baton.EndLocation.FuelWeight.TotalKilograms:N1} kgs / {baton.EndLocation.FuelWeight.TotalPounds:N1} lbs");
            sb.AppendLine($"  Location :                 {baton.EndLocation.Position.ToString().Replace(Convert.ToChar("°"), Convert.ToChar("*"))}");
            sb.AppendLine($"  Airport :                  {baton.EndLocation.Airport.ICAO} ({baton.EndLocation.Airport.AirportName}) - {baton.EndLocation.AirportDistance.TotalNauticalMiles:N1} nm");
            sb.AppendLine($"  Weather :                  {baton.EndLocation.Weather}");
            sb.AppendLine("");

            sb.AppendLine("Summary:");
            sb.AppendLine($"  Baton Auto Pickup :        {(baton.AutoBaton ? "YES" : "NO")}");
            sb.AppendLine($"  Autopilot Disabled :       {(baton.DisableAP ? "YES" : "NO")}");
            sb.AppendLine($"  Direct Distance :          {baton.StartLocation.Airport.Position.DistanceTo(baton.EndLocation.Airport.Position).TotalNauticalMiles:N1} nm");
            sb.AppendLine($"  Flight Distance :          {baton.EnrouteData.FlightDistance.TotalNauticalMiles:N1} nm");
            sb.AppendLine($"  Flight Time :              {baton.EnrouteData.FlightTime:hh\\:mm\\:ss}");
            sb.AppendLine($"  Baton Time :               {baton.GetBatonTime("hh\\:mm\\:ss")}");
            sb.AppendLine("");

            sb.Append("  VALID :                    ");

            if (baton.Crashed)
                sb.AppendLine("CRASHED");
            else if (baton.Aborted)
                sb.AppendLine("ABORTED");
            else
                sb.AppendLine(baton.FlightStatus.ToString());

            sb.AppendLine($"  Validation ID :            {baton.GetValidationID()}");
            sb.AppendLine("");

            sb.AppendLine("Errors:");

            if (baton.Errors.Count == 0)
                sb.AppendLine("  NO ERRORS");
            else
            {
                sb.AppendLine("Date / Time(UTC); Latitude; Longitude; Altitude; GS : ERROR");

                foreach (var item in baton.Errors)
                {
                    sb.AppendLine($"{item.ErrorDateTime.ToLongString()}; {item.FlightPoint.Position.Lat}; {item.FlightPoint.Position.Long}; " +
                        $"{item.FlightPoint.GS.TotalKnots:N1} : {item.ErrorMessage}");
                }
            }

            sb.AppendLine("");

            sb.AppendLine("Flight-Points:");
            sb.AppendLine("Date / Time(UTC); Latitude; Longitude; Altitude; VS; GS; TAS; IAS; Mach; Fuel(lbs); Wind Direction; Wind Speed; Pitch; Bank; OnGround;");

            foreach (var item in baton.FlightPoints)
            {
                sb.AppendLine($"{item.PointDateTime.ToLongString()}; {item.Position.Lat}; {item.Position.Long}; {item.Altitude.TotalFeet:N1}; {item.VS.TotalFPM:N1}; " +
                    $"{item.GS.TotalKnots:N1}; {item.TAS.TotalKnots:N1}; {item.IAS.TotalKnots:N1}; {item.Mach.TotalMACH:N3}; {item.Fuel.TotalPounds:N1}; " +
                    $"{item.WindDirection:N0}; {item.WindSpeed.TotalKnots:N1}; {item.Pitch:N1}; {item.Bank:N1}; {item.OnGround}");
            }
            
            if (baton.Crashed)
            {
                sb.AppendLine("");
                sb.AppendLine("CRASHED-POINTS:");
                sb.AppendLine("Date / Time(UTC); Latitude; Longitude; Altitude; VS; GS; TAS; IAS; Mach; Fuel(lbs); Wind Direction; Wind Speed; Pitch; Bank; OnGround;");

                foreach (var item in baton.LastPoints)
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
            //sb.AppendLine("Validation-Files:");
            //sb.AppendLine("(just copy the above path+files into your forum-attachment field.)");
            //sb.AppendLine("");
            sb.AppendLine($"This file was created on {DateTime.UtcNow.ToLongString()} UTC");
            sb.AppendLine($"Created by FS-Duenna - V{baton.DuennaVersion} Copyright (c) 2015-{DateTime.UtcNow.Year} Eamonn Watson. All Rights Reserved. http://fsduenna.software");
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
