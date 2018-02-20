using EW.FlightSimulator.Common.Configuration;
using System;
using System.IO;

namespace EW.FlightSimulator.Common.Interfaces
{
    public interface ISimConfig
    {
        Config AllowEngineDamage { get; }
        Config CrashDetection { get; }
        Config CrashTolerance { get; }
        bool FileExists { get; }
        Config General { get; }
        bool IsError { get; }
        bool IsValid { get; }
        DateTime LastUpdated { get; }
        ConfigMessage Message { get; }
        string ErrorMessage { get; }
        Config StressDamage { get; }
        Config UnlimitedFuel { get; }
        FileInfo ConfigFile { get; }
        string ConfigFileContents { get; }


        void Parse(bool force = false);
        void ReadConfig();
    }
}