using System;
using System.IO;

namespace EW.FlightSimulator.Common.Config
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
        string Message { get; }
        Config StressDamage { get; }
        Config UnlimitedFuel { get; }
        FileInfo ConfigFile { get; }
        string ConfigFileContents { get; }


        void Parse(bool force = false);
        void ReadConfig();
    }
}