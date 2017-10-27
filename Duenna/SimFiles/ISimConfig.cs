using System;

namespace EW.Duenna.SimFiles
{
    interface ISimConfig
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

        void Parse();
    }
}