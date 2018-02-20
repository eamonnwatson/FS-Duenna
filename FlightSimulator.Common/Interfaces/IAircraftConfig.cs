using System;
using System.Collections.Generic;
using System.IO;

namespace EW.FlightSimulator.Common.Interfaces
{
    public interface IAircraftConfig
    {
        FileInfo AirFile { get; }
        string AirFileHash { get; }
        FileInfo ConfigFile { get; }
        string ConfigFileContents { get; }
        IDictionary<string, string> Configurations { get; }
        bool FileExists { get; }
        bool IsError { get; }
        bool IsValid { get; }
        DateTime LastUpdated { get; }
        string Message { get; }

        void Parse(bool force = false);
        void ReadConfig();
    }
}