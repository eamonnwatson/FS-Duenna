using EW.FlightSimulator.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;

namespace EW.FlightSimulator.Common.Configuration
{

    sealed class AircraftConfig : IAircraftConfig
    {
        private readonly INIParser parser;
        private const int INTERVAL = 300;

        public bool FileExists { get; }
        public bool IsError { get; private set; }
        public bool IsValid { get; private set; }
        public DateTime LastUpdated { get; private set; }
        public string Message { get; private set; }
        public FileInfo ConfigFile { get; private set; }
        public FileInfo AirFile { get; private set; }
        public IDictionary<string, string> Configurations { get; private set; }
        public string AirFileHash { get; private set; }
        public string ConfigFileContents { get; private set; }

        public AircraftConfig(string flightSimulatorPath, string airFilePath)
        {
            if (!Directory.Exists(flightSimulatorPath))
            {
                IsError = true;
                Message = "Flight Simulator Path not found";
                return;
            }

            var airfile = Path.Combine(flightSimulatorPath, airFilePath);
            var configfile = Path.Combine(flightSimulatorPath, Path.GetDirectoryName(airFilePath), "aircraft.cfg");

            parser = new INIParser(configfile);
            if (File.Exists(airfile))
                AirFile = new FileInfo(airfile);
            else
            {
                IsError = true;
                Message = "Aircraft .air file is missing";
                return;
            }

            if (File.Exists(configfile))
                ConfigFile = new FileInfo(configfile);
            else
            {
                IsError = true;
                Message = "Aircraft.cfg file is missing";
                return;
            }

            Configurations = new Dictionary<string, string>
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
            
            Parse(true);
            ReadConfig();
        }

        public void Parse(bool force = false)
        {
            if ((DateTime.UtcNow - LastUpdated).TotalSeconds < INTERVAL && !force)
                return;

            try
            {
                ConfigFile.Refresh();
                AirFile.Refresh();
            }
            catch (Exception) { }

            try
            {
                Configurations.UpdateDictionary("Cruise Speed", parser.ReadValue("Reference Speeds", "cruise_speed"));
                Configurations.UpdateDictionary("Max IAS", parser.ReadValue("Reference Speeds", "max_indicated_speed"));
                Configurations.UpdateDictionary("Max Mach", parser.ReadValue("Reference Speeds", "max_mach"));
                Configurations.UpdateDictionary("Empty Weight", parser.ReadValue("weight_and_balance", "empty_weight"));
                Configurations.UpdateDictionary("Type Name", parser.ReadValue("General", "atc_type"));
                Configurations.UpdateDictionary("Model Name", parser.ReadValue("General", "atc_model"));
                Configurations.UpdateDictionary("Fuel Flow Scalar", parser.ReadValue("GeneralEngineData", "fuel_flow_scalar"));
                Configurations.UpdateDictionary("Power Scalar", parser.ReadValue("piston_engine", "power_scalar"));
                Configurations.UpdateDictionary("Max Design MP", parser.ReadValue("piston_engine", "max_design_mp"));
                Configurations.UpdateDictionary("Thrust Scalar", parser.ReadValue("propeller", "thrust_scalar"));
                Configurations.UpdateDictionary("Autopilot Avail", parser.ReadValue("autopilot", "autopilot_available"));
                Configurations.UpdateDictionary("Autothrottle Avail", parser.ReadValue("autopilot", "autothrottle_available"));
            }
            catch (Exception ex)
            {
                IsValid = false;
                IsError = true;
                Message = "There was an error parsing the config file. " + ex.Message;
            }

            try
            {
                using (var sha1 = SHA1.Create())
                {
                    using (var stream = AirFile.OpenRead())
                    {
                        AirFileHash = BitConverter.ToString(sha1.ComputeHash(stream)).Replace("-", "").ToLower();
                    }
                }
            }
            catch (Exception ex)
            {
                IsValid = false;
                IsError = true;
                Message = "There was an error hashing the air file. " + ex.Message;
            }

            LastUpdated = DateTime.UtcNow;

        }

        public void ReadConfig()
        {
            try
            {
                ConfigFileContents = File.ReadAllText(ConfigFile.FullName);
            }
            catch (Exception ex)
            {
                ConfigFileContents = "Could not read file : " + ex.Message;
            }
        }
    }
}