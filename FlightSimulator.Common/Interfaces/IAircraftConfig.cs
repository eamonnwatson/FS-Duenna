using System;
using System.Collections.Generic;
using System.IO;

namespace EW.FlightSimulator.Common.Interfaces
{
    public interface IAircraftConfig
    {
        string ConfigFileName { get; }
        DateTime ConfigFileLastWriteTimeUtc { get; }
        long ConfigFileLength { get; }
        string ConfigFileContents { get; }

        string AirFileHash { get; }
        string AirFileName { get; }
        DateTime AirFileLastWriteTimeUtc { get; }
        long AirFileLength { get; }

        IReadOnlyDictionary<string, string> Configurations { get; }

        bool IsError { get; }
        bool IsValid { get; }
        string Message { get; }

        void UpdateConfig(bool force = false);
    }
}