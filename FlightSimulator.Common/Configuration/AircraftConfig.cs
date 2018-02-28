using EW.FlightSimulator.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;

namespace EW.FlightSimulator.Common.Configuration
{

    sealed class AircraftConfig : IAircraftConfig
    {
        private readonly INIParser parser;
        private const int INTERVAL = 300;
        private FileInfo airfileinfo;
        private FileInfo configfileinfo;
        private Dictionary<string, string> configurations;
        private DateTime lastUpdated;

        public string ConfigFileName { get; private set; }
        public DateTime ConfigFileLastWriteTimeUtc { get; private set; }
        public long ConfigFileLength { get; private set; }
        public string ConfigFileContents { get; private set; }

        public string AirFileName { get; private set; }
        public DateTime AirFileLastWriteTimeUtc { get; private set; }
        public long AirFileLength { get; private set; }
        public string AirFileHash { get; private set; }

        public bool IsError { get; private set; }
        public bool IsValid { get; private set; }
        public string Message { get; private set; }
        public IReadOnlyDictionary<string, string> Configurations => configurations;

        public AircraftConfig(string flightSimulatorPath, string airFilePath)
        {
            configurations = new Dictionary<string, string>
            {
                { "Cruise Speed", string.Empty },
                { "Max IAS", string.Empty },
                { "Max Mach", string.Empty },
                { "Empty Weight", string.Empty },
                { "Type Name", string.Empty },
                { "Model Name", string.Empty },
                { "Fuel Flow Scalar", string.Empty },
                { "Power Scalar", string.Empty },
                { "Max Design MP", string.Empty },
                { "Thrust Scalar", string.Empty },
                { "Autopilot Avail", string.Empty },
                { "Autothrottle Avail", string.Empty }
            };

            if (!Directory.Exists(flightSimulatorPath))
            {
                IsError = true;
                Message = "Flight Simulator Path not found";
                return;
            }

            var airfile = Path.Combine(flightSimulatorPath, airFilePath);
            var configfile = Path.Combine(flightSimulatorPath, Path.GetDirectoryName(airFilePath), "aircraft.cfg");

            parser = new INIParser(configfile);
            if (File.Exists(configfile))
            {
                configfileinfo = new FileInfo(configfile);
                ConfigFileName = configfileinfo.FullName;
                ConfigFileLastWriteTimeUtc = configfileinfo.LastWriteTimeUtc;
                ConfigFileLength = configfileinfo.Length;
            }
            else
            {
                IsValid = false;
                IsError = true;
                Message = "Aircraft.cfg File Not Found" + Environment.NewLine;
            }

            if (File.Exists(airfile))
            {
                airfileinfo = new FileInfo(airfile);
                AirFileName = airfileinfo.Name;
                AirFileLastWriteTimeUtc = airfileinfo.LastWriteTimeUtc;
                AirFileLength = airfileinfo.Length;

                try
                {
                    using (var sha1 = SHA1.Create())
                    {
                        using (var stream = airfileinfo.OpenRead())
                        {
                            AirFileHash = BitConverter.ToString(sha1.ComputeHash(stream)).Replace("-", "").ToLower();
                        }
                    }
                }
                catch (Exception ex)
                {
                    IsValid = false;
                    IsError = true;
                    Message += "There was an error hashing the air file. " + ex.Message + Environment.NewLine;
                }
            }
            else
            {
                IsValid = false;
                IsError = true;
                Message = "Aircraft INI File Not Found" + Environment.NewLine;
            }

            try
            {
                configurations.UpdateDictionary("Cruise Speed", parser.ReadValue("Reference Speeds", "cruise_speed"));
                configurations.UpdateDictionary("Max IAS", parser.ReadValue("Reference Speeds", "max_indicated_speed"));
                configurations.UpdateDictionary("Max Mach", parser.ReadValue("Reference Speeds", "max_mach"));
                configurations.UpdateDictionary("Empty Weight", parser.ReadValue("weight_and_balance", "empty_weight"));
                configurations.UpdateDictionary("Type Name", parser.ReadValue("General", "atc_type"));
                configurations.UpdateDictionary("Model Name", parser.ReadValue("General", "atc_model"));
                configurations.UpdateDictionary("Fuel Flow Scalar", parser.ReadValue("GeneralEngineData", "fuel_flow_scalar"));
                configurations.UpdateDictionary("Power Scalar", parser.ReadValue("piston_engine", "power_scalar"));
                configurations.UpdateDictionary("Max Design MP", parser.ReadValue("piston_engine", "max_design_mp"));
                configurations.UpdateDictionary("Thrust Scalar", parser.ReadValue("propeller", "thrust_scalar"));
                configurations.UpdateDictionary("Autopilot Avail", parser.ReadValue("autopilot", "autopilot_available"));
                configurations.UpdateDictionary("Autothrottle Avail", parser.ReadValue("autopilot", "autothrottle_available"));
            }
            catch (Exception ex)
            {
                IsValid = false;
                IsError = true;
                Message += "There was an error parsing the config file : " + ex.Message;
            }

            IsValid = true;

            UpdateConfig(true);
        }

        public void UpdateConfig(bool force = false)
        {
            if ((DateTime.UtcNow - lastUpdated).TotalSeconds < INTERVAL && !force)
                return;

            try
            {
                configfileinfo.Refresh();
                ConfigFileName = configfileinfo.FullName;
                ConfigFileLastWriteTimeUtc = configfileinfo.LastWriteTimeUtc;
                ConfigFileLength = configfileinfo.Length;
            }
            catch (Exception) { }

            try
            {
                ConfigFileContents = File.ReadAllText(configfileinfo.FullName);
            }
            catch (Exception ex)
            {
                ConfigFileContents = "Could not read file : " + ex.Message;
            }

            lastUpdated = DateTime.UtcNow;
        }

    }
}