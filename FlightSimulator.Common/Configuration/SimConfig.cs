using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Configuration
{
    public abstract class SimConfig
    {
        internal INIParser parser;
        private const int INTERVAL = 300;

        public bool FileExists { get; internal set; }
        public bool IsError { get; protected set; }
        public bool IsValid { get; protected set; }
        public DateTime LastUpdated { get; private set; }
        public string ErrorMessage { get; internal set; }
        public ConfigMessage Message { get; internal set; }
        public FileInfo ConfigFile { get; private set; }

        public SimConfig(string location)
        {
            Message = new ConfigMessage();
            UpdateConfigLocation(location);
        }

        protected SimConfig() { }

        public void Parse(bool force = false)
        {
            if ((DateTime.UtcNow - LastUpdated).TotalSeconds < INTERVAL && !force)
                return;

            LastUpdated = DateTime.UtcNow;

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
                var messages = GetConfig();
                messages.Add(new Config("CrashTolerance", parser.ReadValue("REALISM", "CrashTolerance"), "1"));
                messages.Add(new Config("General", parser.ReadValue("REALISM", "General"), "1"));
                messages.Add(new Config("StressDamage", parser.ReadValue("REALISM", "StressDamage"), "true"));
                messages.Add(new Config("UnlimitedFuel", parser.ReadValue("REALISM", "UnlimitedFuel"), "false"));

                IsValid = true;
                foreach (var item in messages)
                {
                    if (!item.IsValid)
                        IsValid = false;
                }

                Message.Clear();
                Message.AddRange(messages);
            }
            catch (Exception ex)
            {
                IsValid = false;
                IsError = true;
                ErrorMessage = "There was an error parsing the config file. " + ex.Message;
            }

        }

        public void UpdateConfigLocation(string location)
        {
            try
            {
                parser = new INIParser(location);
                FileExists = false;
                if (File.Exists(location))
                {
                    FileExists = true;
                    ConfigFile = new FileInfo(location);
                }
            }
            catch (Exception)
            {
                FileExists = false;
                IsValid = false;
                IsError = true;
                ErrorMessage = "Unable to find INI file";
            }

            Parse(true);
        }

        protected virtual ConfigMessage GetConfig()
        {
            var output = new ConfigMessage();

            output.Add(new Config("CrashDetection", parser.ReadValue("REALISM", "CrashDetection"), "true"));

            return output;
        }

    }

    public class FS9Config : SimConfig
    {
        public FS9Config(string location) : base(location)
        {
        }

        protected override ConfigMessage GetConfig()
        {
            var output = new ConfigMessage();

            output.Add(new Config("CrashDetection", parser.ReadValue("REALISM", "CrashDetection"), "1"));

            return output;
        }
    }

    public class FSXConfig : SimConfig
    {
        public FSXConfig(string location) : base(location)
        {
        }
    }

    public class P3DConfig : SimConfig
    {
        public P3DConfig(string location) : base(location)
        {
        }
    }

    public class FS2020Config : SimConfig
    {
        public FS2020Config()
        {
            Message = new ConfigMessage();
            FileExists = true;
            IsValid = true;
        }
    }

    public class NullConfig : SimConfig
    {
        public static NullConfig NullInstance => instance.Value;

        private static readonly Lazy<NullConfig> instance = new Lazy<NullConfig>(() => new NullConfig() { IsError = true, IsValid = false });
    }
}
