using EW.FlightSimulator.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Configuration
{
    class FSXConfig : ISimConfig
    {
        private readonly INIParser parser;
        private const int INTERVAL = 300;

        public Config AllowEngineDamage { get; private set; }
        public Config CrashDetection { get; private set; }
        public Config CrashTolerance { get; private set; }
        public bool FileExists { get; }
        public Config General { get; private set; }
        public bool IsError { get; private set; }
        public bool IsValid { get; private set; }
        public DateTime LastUpdated { get; private set; }
        public string ErrorMessage { get; private set; }
        public ConfigMessage Message { get; private set; }
        public Config StressDamage { get; private set; }
        public Config UnlimitedFuel { get; private set; }
        public FileInfo ConfigFile { get; }
        public string ConfigFileContents { get; private set; }

        public FSXConfig(string filePath)
        {
            Message = new ConfigMessage();
            parser = new INIParser(filePath);
            if (File.Exists(filePath))
            {
                FileExists = true;
                ConfigFile = new FileInfo(filePath);
            }

            Parse(true);
        }

        public void Parse(bool force = false)
        {
            if ((DateTime.UtcNow - LastUpdated).TotalSeconds < INTERVAL && !force)
                return;

            LastUpdated = DateTime.UtcNow;

            ReadConfig();

            if (!FileExists)
            {
                IsValid = false;
                IsError = true;
                ErrorMessage = "Config file cannot be found";
                return;
            }

            try
            {
                ConfigFile.Refresh();
            }
            catch (Exception) { }

            try
            {
                //AllowEngineDamage = new Config("AllowEngineDamange", parser.ReadValue("REALISM", "AllowEngineDamage"), "true");
                CrashDetection = new Config("CrashDetection", parser.ReadValue("REALISM", "CrashDetection"), "true");
                CrashTolerance = new Config("CrashTolerance", parser.ReadValue("REALISM", "CrashTolerance"), "1");
                General = new Config("General", parser.ReadValue("REALISM", "General"), "1");
                StressDamage = new Config("StressDamage", parser.ReadValue("REALISM", "StressDamage"), "true");
                UnlimitedFuel = new Config("UnlimitedFuel", parser.ReadValue("REALISM", "UnlimitedFuel"), "false");

                IsValid = CrashDetection.IsValid &&
                          CrashTolerance.IsValid &&
                          General.IsValid &&
                          StressDamage.IsValid &&
                          UnlimitedFuel.IsValid;

                Message.Clear();
                //Message.Add(AllowEngineDamage);
                Message.Add(CrashDetection);
                Message.Add(CrashTolerance);
                Message.Add(General);
                Message.Add(StressDamage);
                Message.Add(UnlimitedFuel);

            }
            catch (Exception ex)
            {
                IsValid = false;
                IsError = true;
                ErrorMessage = "There was an error parsing the config file. " + ex.Message;
            }

        }

        private void ReadConfig()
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
