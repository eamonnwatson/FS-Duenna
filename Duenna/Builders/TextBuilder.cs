using EW.Duenna.Enums;
using EW.Duenna.Interfaces;
using EW.FlightSimulator.Common;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace EW.Duenna.Builders
{
    class TextBuilder : ITextBuilder, IExpectTextBuilder
    {
        private Baton baton;

        private TextBuilder() { }

        public static ITextBuilder CreateBuilder()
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
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");

            var sb = new StringBuilder();

            sb.AppendLine($"Flight Log -- from FS-Duenna v" + baton.DuennaVersion.ToString());
#if BETA
            sb.AppendLine("BETA VERSION");
#elif RC
            sb.AppendLine("RELEASE CANDIDATE VERSION");
#endif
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
                sb.AppendLine($"  {(item.Item + " :"),-27}{item.Value} [{(item.IsValid ? "OK" : "NOT OK - SHOULD BE " + item.ExpectedValue)}]");
            }
            sb.AppendLine();

            sb.AppendLine("Aircraft:");
            sb.AppendLine($"  Aircraft :                 {baton.Aircraft.Name} ({baton.Aircraft.EngineCount} {baton.Aircraft.EngineType})");
            sb.AppendLine($"  Aircraft CFG File :        {baton.Aircraft.AircraftConfig.ConfigFileName}");
            sb.AppendLine($"  Aircraft CFG Last Update : {baton.Aircraft.AircraftConfig.ConfigFileLastWriteTimeUtc.ToLongString()} UTC");
            sb.AppendLine($"  Aircraft CFG Size :        {baton.Aircraft.AircraftConfig.ConfigFileLength:N0} bytes");
            sb.AppendLine($"  ATC Type / Model :         {baton.Aircraft.AircraftConfig.Configurations["Type Name"]} / {baton.Aircraft.AircraftConfig.Configurations["Model Name"]}");
            sb.AppendLine($"  Airfile :                  {baton.Aircraft.AircraftConfig.AirFileName} - {baton.Aircraft.AircraftConfig.AirFileLastWriteTimeUtc.ToLongString()} UTC - {baton.Aircraft.AircraftConfig.AirFileLength:N0} bytes");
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
            sb.AppendLine($"  Min/Max G Force :          {baton.EnrouteData.MinGs:F2}G / {baton.EnrouteData.MaxGs:F2}G");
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
            sb.AppendLine($"  WEP Time :                 {baton.EnrouteData.WepTime:hh\\:mm\\:ss}");
            sb.AppendLine($"  Flight aborted :           {(baton.FlightStatus == FlightStatus.ABORTED ? "YES" : "NO")}");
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

            sb.AppendLine($"  VALID :                    {OutputFlightStatus()}");
            sb.AppendLine($"  Validation ID :            {baton.GetValidationID()}");
            sb.AppendLine("");

            sb.AppendLine("Flight Errors:");

            if (baton.Errors.Count + baton.Warnings.Count == 0)
                sb.AppendLine("  NO ERRORS");
            else
            {
                sb.AppendLine("Date / Time(UTC);    Latitude;         Longitude;         Altitude;      GS; ERROR / WARNING");

                var errors = new List<FlightError>(baton.Errors);
                errors.AddRange(baton.Warnings);
                errors = errors.OrderBy(a => a.ErrorDateTime).ToList();

                foreach (var item in errors)
                {
                    sb.AppendLine(OutputFlightError(item));
                }
            }

            sb.AppendLine("");

            sb.AppendLine("Flight-Points:");
            sb.AppendLine("Date / Time(UTC);    Latitude;         Longitude;         Altitude; Hdg(T);        VS;      GS;     TAS;     IAS;  Mach; Fuel(kgs); Wind Dir; Wind Speed; Headwind; Pitch;   Bank; OnGround; Stall;");

            foreach (var item in baton.FlightPoints)
            {
                sb.AppendLine(OutputFlightPoint(item));
            }
            
            if (baton.FlightStatus == FlightStatus.CRASHED)
            {
                sb.AppendLine("");
                sb.AppendLine("CRASHED-POINTS:");
                sb.AppendLine("Date / Time(UTC);    Latitude;         Longitude;         Altitude; Hdg(T);        VS;      GS;     TAS;     IAS;  Mach; Fuel(kgs); Wind Dir; Wind Speed; Headwind; Pitch;   Bank; OnGround; Stall;");

                foreach (var item in baton.LastPoints)
                {
                    sb.AppendLine(OutputFlightPoint(item));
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

            sb.AppendLine("@TRACKINGDATA@");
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
            sb.Append(" UTC (INTERNET) ");

            if (timeDiff.TotalSeconds > 0)
            {
                sb.Append(" : SYSTEM ");
                sb.Append(timeDiff.TotalSeconds.ToString("+#;-#;0"));
                sb.Append(" SECONDS");
            }

            return sb.ToString();

        }

        private string OutputFlightStatus()
        {
            switch (baton.FlightStatus)
            {
                case FlightStatus.VALID:
                    return "VALID FLIGHT";
                case FlightStatus.CAUTION:
                    return "POSSIBLE VIOLATION";
                case FlightStatus.ABORTED:
                    return "ABORTED FLIGHT";
                case FlightStatus.CRASHED:
                    return "CRASHED";
                case FlightStatus.INVALID:
                default:
                    return "INVALID FLIGHT";
            }
            
        }

        private string OutputFlightPoint(FlightPoint item)
        {
            return $"{item.PointDateTime.ToLongString(),-19}; {item.Position.Lat,-16}; {item.Position.Long,-17}; {item.Altitude.TotalFeet,8:N1}; " +
                    $"{item.Heading,6:N0}; {item.VS.TotalFPM,9:N1}; " +
                    $"{item.GS.TotalKnots,7:N1}; {item.TAS.TotalKnots,7:N1}; {item.IAS.TotalKnots,7:N1}; {item.Mach.TotalMACH,5:N3}; {item.Fuel.TotalKilograms,9:N1}; " +
                    $"{item.WindDirection,8:N0}; {item.WindSpeed.TotalKnots,10:N1}; {item.HeadWind.TotalKnots,8:N1}; {item.Pitch,5:N1}; {item.Bank,6:N1}; {item.OnGround,8}; {item.Stall,5};";
        }

        private string OutputFlightError(FlightError item)
        {
            return $"{item.ErrorDateTime.ToLongString(),-19}; {item.FlightPoint.Position.Lat,-16}; {item.FlightPoint.Position.Long,-17}; {item.FlightPoint.Altitude.TotalFeet,8:N1}; " +
                        $"{item.FlightPoint.GS.TotalKnots,7:N1}; {item.ErrorMessage}";
        }

        //private string OutputSimConfigDifferences()
        //{
        //    var sb = new StringBuilder();
        //    sb.AppendLine("");
        //    sb.AppendLine("Simulator File Changes");

        //    var diff = baton.SimConfigDiff;
        //    var old = baton.StartingSimConfig.Split('\n');
        //    var @new = baton.EndingSimConfig.Split('\n');

        //    for (int i = 0; i < diff.Length; i++)
        //    {
        //        var item = diff[i];
        //        for (int x = 0; x < item.deletedA; x++)
        //        {
        //            sb.AppendLine("REMOVED  : " + old[item.StartA + x].Replace('\r', '\0'));
        //        }

        //        for (int x = item.StartB; x < item.StartB + item.insertedB; x++)
        //        {
        //            sb.AppendLine("INSERTED : " + @new[x].Replace('\r', '\0'));
        //        }
        //        sb.AppendLine("----------------------------------------------------");
        //    }

        //    return sb.ToString();

        //}

        //private string OutputAirConfigDifferences()
        //{
        //    var sb = new StringBuilder();
        //    sb.AppendLine("");
        //    sb.AppendLine("Aircraft.CFG File Changes");

        //    var diff = baton.SimConfigDiff;
        //    var old = baton.StartingAircraftConfig.Split('\n');
        //    var @new = baton.EndingAircraftConfig.Split('\n');

        //    for (int i = 0; i < diff.Length; i++)
        //    {
        //        var item = diff[i];
        //        for (int x = 0; x < item.deletedA; x++)
        //        {
        //            sb.AppendLine("REMOVED  : " + old[item.StartA + x].Replace('\r', '\0'));
        //        }

        //        for (int x = item.StartB; x < item.StartB + item.insertedB; x++)
        //        {
        //            sb.AppendLine("INSERTED : " + @new[x].Replace('\r', '\0'));
        //        }
        //        sb.AppendLine("----------------------------------------------------");
        //    }

        //    return sb.ToString();

        //}

    }
}
