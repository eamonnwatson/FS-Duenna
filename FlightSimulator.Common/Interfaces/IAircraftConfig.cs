using System;
using System.Collections.Generic;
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
        IDictionary<string, string> Configurations { get; }
        string AirFileHash { get; }
        string ConfigFileContents { get; }

        void Parse(bool force = false);
        void ReadConfig();
    }
}