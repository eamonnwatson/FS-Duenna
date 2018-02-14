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
        public string Message { get; private set; }
        public Config StressDamage { get; private set; }
        public Config UnlimitedFuel { get; private set; }
        public FileInfo ConfigFile { get; }
        public string ConfigFileContents { get; private set; }

        public FSXConfig(string filePath)
        {
            parser = new INIParser(filePath);
            if (File.Exists(filePath))
            {
                FileExists = true;
                ConfigFile = new FileInfo(filePath);
            }

            Parse(true);
            ReadConfig();
        }

        public void Parse(bool force = false)
        {
            if ((DateTime.UtcNow - LastUpdated).TotalSeconds < INTERVAL && !force)
                return;

            if (!FileExists)
            {
                IsError = true;
                Message = "Config file cannot be found";
            }

            try
            {
                ConfigFile.Refresh();
            }
            catch (Exception) { }

            try
            {
                AllowEngineDamage = new Config(parser.ReadValue("REALISM", "AllowEngineDamage"), "true");
                CrashDetection = new Config(parser.ReadValue("REALISM", "CrashDetection"), "true");
                CrashTolerance = new Config(parser.ReadValue("REALISM", "CrashTolerance"), "1");
                General = new Config(parser.ReadValue("REALISM", "General"), "1");
                StressDamage = new Config(parser.ReadValue("REALISM", "StressDamage"), "true");
                UnlimitedFuel = new Config(parser.ReadValue("REALISM", "UnlimitedFuel"), "false");

                IsValid = AllowEngineDamage.IsValid &&
                          CrashDetection.IsValid &&
                          CrashTolerance.IsValid &&
                          General.IsValid &&
                          StressDamage.IsValid &&
                          UnlimitedFuel.IsValid;

                Message = string.Join(Environment.NewLine, "AllowEngineDamage : " + AllowEngineDamage.Message,
                                                           "CrashDetection : " + CrashDetection.Message,
                                                           "CrashTolerance : " + CrashTolerance.Message,
                                                           "General : " + General.Message,
                                                           "StressDamage : " + StressDamage.Message,
                                                           "UnlimitedFuel : " + UnlimitedFuel.Message);

                LastUpdated = DateTime.UtcNow;
            }
            catch (Exception ex)
            {
                IsValid = false;
                IsError = true;
                Message = "There was an error parsing the config file. " + ex.Message;
            }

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
