using EW.FlightSimulator.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Configuration
{
    //class FSXConfig : ISimConfig
    //{
    //    private readonly INIParser parser;
    //    private const int INTERVAL = 300;

    //    public Config AllowEngineDamage { get; private set; }
    //    public Config CrashDetection { get; private set; }
    //    public Config CrashTolerance { get; private set; }
    //    public bool FileExists { get; }
    //    public Config General { get; private set; }
    //    public bool IsError { get; private set; }
    //    public bool IsValid { get; private set; }
    //    public DateTime LastUpdated { get; private set; }
    //    public string ErrorMessage { get; private set; }
    //    public ConfigMessage Message { get; private set; }
    //    public Config StressDamage { get; private set; }
    //    public Config UnlimitedFuel { get; private set; }
    //    public FileInfo ConfigFile { get; }

    //    public FSXConfig(string filePath)
    //    {
    //        Message = new ConfigMessage();
    //        parser = new INIParser(filePath);
    //        if (File.Exists(filePath))
    //        {
    //            FileExists = true;
    //            ConfigFile = new FileInfo(filePath);
    //        }

    //        Parse(true);
    //    }

    //    public void Parse(bool force = false)
    //    {
    //        if ((DateTime.UtcNow - LastUpdated).TotalSeconds < INTERVAL && !force)
    //            return;

    //        LastUpdated = DateTime.UtcNow;

    //        if (!FileExists)
    //        {
    //            IsValid = false;
    //            IsError = true;
    //            ErrorMessage = "Config file cannot be found";
    //            return;
    //        }

    //        try
    //        {
    //            ConfigFile.Refresh();
    //        }
    //        catch (Exception) { }


    //    }

    //}
}
