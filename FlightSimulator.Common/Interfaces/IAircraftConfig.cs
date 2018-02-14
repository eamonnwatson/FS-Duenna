using System;
using System.IO;

namespace EW.FlightSimulator.Common.Interfaces
{
    public interface IAircraftConfig
    {
        bool FileExists { get; }
        bool IsError { get; }
        bool IsValid { get; }
        DateTime LastUpdated { get; }
        string Message { get; }
        FileInfo ConfigFile { get; }
        FileInfo AirFile { get; }
        string AirFileHash { get; }
        string ConfigFileContents { get; }

        void Parse(bool force = false);
        void ReadConfig();
    }
}