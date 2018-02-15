using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna
{
    class TextBuilder
    {
        public string Build(Baton batonData)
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
            sb.AppendLine($"  Airport :                  {batonData.StartLocation.Airport.ICAO} ({batonData.StartLocation.Airport.AirportName}) - {batonData.StartLocation.Airport.Distance.TotalNauticalMiles:N1} nm");
            sb.AppendLine($"  Weather :                  ");
            sb.AppendLine("");

            sb.AppendLine("Enroute:");
            sb.AppendLine($"  Max Groundspeed :          {batonData.EnrouteData.MaxGS.TotalKnots:N1} kts");
            sb.AppendLine($"  Max IAS :                  {batonData.EnrouteData.MaxIAS.TotalKnots:N1} kts");
            sb.AppendLine($"  Max Altitude :             {batonData.EnrouteData.MaxAlt.TotalFeet:N1} ft");
            sb.AppendLine($"  Max Mach :                 M{batonData.EnrouteData.MaxMach.TotalMACH:N3}");
            sb.AppendLine($"  Avg Groundspeed :          ");
            sb.AppendLine($"  Avg IAS :                  ");
            sb.AppendLine($"  Avg Altitude :             ");
            sb.AppendLine($"  Avg Altitude AGL :         ");
            sb.AppendLine($"  Avg Head / Tailwind :      ");
            sb.AppendLine($"  Roll count / Time :        {batonData.EnrouteData.InvertedCount:N0} / {batonData.EnrouteData.InvertedTime:hh\\:mm\\:ss}");
            sb.AppendLine($"  Overspeed Count / Time :   {batonData.EnrouteData.OverspeedCount:N0} / {batonData.EnrouteData.OverspeedTime:hh\\:mm\\:ss}");
            sb.AppendLine($"  Flight aborted :           ");
            sb.AppendLine($"  Error count :              Error(s)");
            sb.AppendLine("");

            sb.AppendLine("Landing:");
            sb.AppendLine($"  System Time UTC :          {OutputDateTime(batonData.EndLocation.InternetDateTime, batonData.EndLocation.SystemDateTime)}");
            sb.AppendLine($"  FS Time UTC :              {batonData.EndLocation.FSUTCTime.ToLongString()} UTC");
            sb.AppendLine($"  FS Time Local :            {batonData.EndLocation.FSLocalTime.ToLongString()} UTC");
            sb.AppendLine($"  Aircraft gross weight :    {batonData.EndLocation.GrossWeight.TotalKilograms:N1} kgs / {batonData.EndLocation.GrossWeight.TotalPounds:N1} lbs");
            sb.AppendLine($"  Fuel weight :              {batonData.EndLocation.FuelWeight.TotalKilograms:N1} kgs / {batonData.EndLocation.FuelWeight.TotalPounds:N1} lbs");
            sb.AppendLine($"  Location :                 {batonData.EndLocation.Position.ToString().Replace(Convert.ToChar("°"), Convert.ToChar("*"))}");
            sb.AppendLine($"  Airport :                  {batonData.EndLocation.Airport.ICAO} ({batonData.EndLocation.Airport.AirportName}) - {batonData.EndLocation.Airport.Distance.TotalNauticalMiles:N1} nm");
            sb.AppendLine($"  Weather :                  ");
            sb.AppendLine("");

            sb.AppendLine("Summary:");
            sb.AppendLine($"  Baton Auto Pickup :        ");
            sb.AppendLine($"  Autopilot Disabled :       ");
            sb.AppendLine($"  Direct Distance :          ");
            sb.AppendLine($"  Flight Distance :          ");
            sb.AppendLine($"  Flight Time :              ");
            sb.AppendLine($"  Baton Time :               ");
            sb.AppendLine("");

            sb.AppendLine("  VALID :                    ");
            sb.AppendLine("  Validation ID :            ");
            sb.AppendLine("");

            sb.AppendLine("Errors:");
            sb.AppendLine("");

            sb.AppendLine("Flight-Points:");
            sb.AppendLine("Date / Time(UTC); Latitude; Longitude; Altitude; VS; GS; TAS; IAS; Mach; Fuel(lbs); Wind Direction; Wind Speed; Pitch; Bank; OnGround;");

            sb.Append("[/CERTIFY][CERTIFY-ID]");

            sb.AppendLine("[/CERTIFY-ID]");

            sb.AppendLine("");
            sb.AppendLine("Validation-Files:");
            sb.AppendLine("(just copy the above path+files into your forum-attachment field.)");
            sb.AppendLine("");
            sb.AppendLine($"This file was created on {DateTime.UtcNow.ToLongString()} UTC");
            sb.AppendLine("Created by FS-Duenna - V Copyright (c) 2015-2018 Eamonn Watson / Johannes Mueller. All Rights Reserved. http://fsduenna.software");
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
