using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using EW.FlightSimulator.Common.Interfaces;
using EW.FlightSimulator.Common.Configuration;

namespace EW.FlightSimulator.Common.Data
{
    public sealed class FlightSimulator9 : IFlightSim
    {
        public string Name => "Flight Simulator 9";
        public string ShortName => "FS2004";
        public ISimConfig SimulatorConfig { get; } = NullConfig.NullInstance;
        public string FlightSimulatorPath { get; }
        public string FSEXEVersion { get; }
        public int OverspeedTimeLimit { get; } = 60;
        public string FSUIPCVersionNeeded => "3.999z";

        internal FlightSimulator9(string fsLocation)
        {
            var cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\FS9\FS9.cfg");
            if (File.Exists(cfgPath))
                SimulatorConfig = new FS9Config(cfgPath);

            FlightSimulatorPath = fsLocation;
            if (File.Exists(Path.Combine(fsLocation, "fs9.exe")))
                FSEXEVersion = FileVersionInfo.GetVersionInfo(Path.Combine(fsLocation, "fs9.exe")).ProductVersion;

        }

        //public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) 
        //    => new DateTime(year, 1, 1, hour, minute, second).AddDays(doy - 1);

        public bool CheckFSUIPCVersion(Version fsuipc)
            => fsuipc >= new Version(3, 999, 26);
    }

    public sealed class FlightSimulatorX : IFlightSim
    {
        public string Name => "Flight Simulator X";
        public string ShortName => "FSX";
        public ISimConfig SimulatorConfig { get; } = NullConfig.NullInstance;
        public string FlightSimulatorPath { get; }
        public string FSEXEVersion { get; }
        public int OverspeedTimeLimit { get; } = 90;
        public string FSUIPCVersionNeeded => "4.950";

        internal FlightSimulatorX(string fsLocation)
        {
            var cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\FSX\FSX.cfg");
            if (File.Exists(cfgPath))
                SimulatorConfig = new FSXConfig(cfgPath);

            FlightSimulatorPath = fsLocation;
            if (File.Exists(Path.Combine(fsLocation, "fsx.exe")))
                FSEXEVersion = FileVersionInfo.GetVersionInfo(Path.Combine(fsLocation, "fsx.exe")).ProductVersion;
        }

        //public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) 
        //    => new DateTime(year, month, day, hour, minute, second);

        public bool CheckFSUIPCVersion(Version fsuipc)
            => fsuipc >= new Version(4, 950);
    }

    public sealed class FlightSimulatorX_SE : IFlightSim
    {
        public string Name => "Flight Simulator X: Steam Edition";
        public string ShortName => "FSX:SE";
        public ISimConfig SimulatorConfig { get; } = NullConfig.NullInstance;
        public string FlightSimulatorPath { get; }
        public string FSEXEVersion { get; }
        public int OverspeedTimeLimit { get; } = 90;
        public string FSUIPCVersionNeeded => "4.950";

        internal FlightSimulatorX_SE(string fsLocation)
        {
            var cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\FSX-SE\FSX_SE.cfg");
            if (File.Exists(cfgPath))
                SimulatorConfig = new FSXConfig(cfgPath);
            else
            {
                cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\FSX\FSX.cfg");
                if (File.Exists(cfgPath))
                    SimulatorConfig = new FSXConfig(cfgPath);
            }

            FlightSimulatorPath = fsLocation;
            if (File.Exists(Path.Combine(fsLocation, "fsx.exe")))
                FSEXEVersion = FileVersionInfo.GetVersionInfo(Path.Combine(fsLocation, "fsx.exe")).ProductVersion;

        }

        //public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) 
        //    => new DateTime(year, month, day, hour, minute, second);

        public bool CheckFSUIPCVersion(Version fsuipc)
            => fsuipc >= new Version(4, 950);
    }

    public sealed class Prepar3Dv1 : IFlightSim
    {
        public string Name => "Prepar3D v1";
        public string ShortName => "P3Dv1";
        public ISimConfig SimulatorConfig { get; } = NullConfig.NullInstance;
        public string FlightSimulatorPath { get; }
        public string FSEXEVersion { get; }
        public int OverspeedTimeLimit { get; } = 90;
        public string FSUIPCVersionNeeded => "4.950";

        internal Prepar3Dv1(string fsLocation)
        {
            var cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Lockheed Martin\Prepar3D v1\Prepar3D.cfg");
            if (File.Exists(cfgPath))
                SimulatorConfig = new P3DConfig(cfgPath);

            FlightSimulatorPath = fsLocation;
            if (File.Exists(Path.Combine(fsLocation, "prepar3d.exe")))
                FSEXEVersion = FileVersionInfo.GetVersionInfo(Path.Combine(fsLocation, "prepar3d.exe")).ProductVersion;

        }

        //public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) 
        //    => new DateTime(year, month, day, hour, minute, second);

        public bool CheckFSUIPCVersion(Version fsuipc)
            => fsuipc >= new Version(4, 950);
    }

    public sealed class Prepar3Dv2 : IFlightSim
    {
        public string Name => "Prepar3D v2";
        public string ShortName => "P3Dv2";
        public ISimConfig SimulatorConfig { get; } = NullConfig.NullInstance;
        public string FlightSimulatorPath { get; }
        public string FSEXEVersion { get; }
        public int OverspeedTimeLimit { get; } = 90;
        public string FSUIPCVersionNeeded => "4.950";

        internal Prepar3Dv2(string fsLocation)
        {
            var cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Lockheed Martin\Prepar3D v2\Prepar3D.cfg");
            if (File.Exists(cfgPath))
                SimulatorConfig = new P3DConfig(cfgPath);

            FlightSimulatorPath = fsLocation;
            if (File.Exists(Path.Combine(fsLocation, "prepar3d.exe")))
                FSEXEVersion = FileVersionInfo.GetVersionInfo(Path.Combine(fsLocation, "prepar3d.exe")).ProductVersion;
        }

        //public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) 
        //    => new DateTime(year, month, day, hour, minute, second);

        public bool CheckFSUIPCVersion(Version fsuipc)
            => fsuipc >= new Version(4, 950);
    }

    public sealed class Prepar3Dv3 : IFlightSim
    {
        public string Name => "Prepar3D v3";
        public string ShortName => "P3Dv3";
        public ISimConfig SimulatorConfig { get; } = NullConfig.NullInstance;
        public string FlightSimulatorPath { get; }
        public string FSEXEVersion { get; }
        public int OverspeedTimeLimit { get; } = 90;
        public string FSUIPCVersionNeeded => "4.950";

        internal Prepar3Dv3(string fsLocation)
        {
            var cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Lockheed Martin\Prepar3D v3\Prepar3D.cfg");
            if (File.Exists(cfgPath))
                SimulatorConfig = new P3DConfig(cfgPath);

            FlightSimulatorPath = fsLocation;
            if (File.Exists(Path.Combine(fsLocation, "prepar3d.exe")))
                FSEXEVersion = FileVersionInfo.GetVersionInfo(Path.Combine(fsLocation, "prepar3d.exe")).ProductVersion;
        }

        //public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) 
        //    => new DateTime(year, month, day, hour, minute, second);

        public bool CheckFSUIPCVersion(Version fsuipc)
            => fsuipc >= new Version(4, 950);
    }

    public sealed class Prepar3Dv4 : IFlightSim
    {
        public string Name => "Prepar3D v4";
        public string ShortName => "P3Dv4";
        public ISimConfig SimulatorConfig { get; } = NullConfig.NullInstance;
        public string FlightSimulatorPath { get; }
        public string FSEXEVersion { get; }
        public int OverspeedTimeLimit { get; } = 90;
        public string FSUIPCVersionNeeded => "5.1";

        internal Prepar3Dv4(string fsLocation)
        {
            var cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Lockheed Martin\Prepar3D v4\Prepar3D.cfg");
            if (File.Exists(cfgPath))
                SimulatorConfig = new P3DConfig(cfgPath);

            FlightSimulatorPath = fsLocation;
            if (File.Exists(Path.Combine(fsLocation, "prepar3d.exe")))
                FSEXEVersion = FileVersionInfo.GetVersionInfo(Path.Combine(fsLocation, "prepar3d.exe")).ProductVersion;
        }

        //public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) 
        //    => new DateTime(year, month, day, hour, minute, second);

        public bool CheckFSUIPCVersion(Version fsuipc)
            => fsuipc >= new Version(5,100);
    }

    public sealed class UnknownFlightSimulator : IFlightSim
    {
        public string Name => "Unknown";
        public string ShortName => "Unknown";
        public ISimConfig SimulatorConfig { get; } = NullConfig.NullInstance;
        public string FlightSimulatorPath { get; }
        public string FSEXEVersion { get; }
        public int OverspeedTimeLimit { get; } = 0;
        public string FSUIPCVersionNeeded => string.Empty;

        private static readonly Lazy<UnknownFlightSimulator> instance = new Lazy<UnknownFlightSimulator>(() => new UnknownFlightSimulator());
        private UnknownFlightSimulator() { }
        internal static UnknownFlightSimulator Instance => instance.Value;

        //public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) 
        //    => DateTime.MinValue;

        public bool CheckFSUIPCVersion(Version fsuipc)
            => fsuipc >= new Version(1,0);
    }

}
