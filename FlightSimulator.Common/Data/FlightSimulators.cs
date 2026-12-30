using EW.FlightSimulator.Common.Configuration;
using EW.FlightSimulator.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Data
{
    public sealed class FlightSimulator9 : IFlightSim
    {
        public string Name => "Flight Simulator 9";
        public string ShortName => "FS2004";
        public SimConfig SimulatorConfig { get; } = NullConfig.NullInstance;
        public string FlightSimulatorPath { get; }
        public string FSEXEVersion { get; }
        public int OverspeedTimeLimit { get; } = 60;
        public string FSUIPCVersionNeeded => "3.999z";

        internal FlightSimulator9(string fsLocation)
        {
            var cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\FS9\FS9.cfg");
            if (File.Exists(cfgPath))
                SimulatorConfig = new FS9Config(cfgPath);
            else
                SimulatorConfig.ErrorMessage = cfgPath + " NOT FOUND";

            FlightSimulatorPath = fsLocation;
            if (File.Exists(Path.Combine(fsLocation, "fs9.exe")))
                FSEXEVersion = FileVersionInfo.GetVersionInfo(Path.Combine(fsLocation, "fs9.exe")).ProductVersion;

        }

        public bool CheckFSUIPCVersion(Version fsuipc)
            => fsuipc >= new Version(3, 999, 26);
    }

    public sealed class FlightSimulatorX : IFlightSim
    {
        public string Name => "Flight Simulator X";
        public string ShortName => "FSX";
        public SimConfig SimulatorConfig { get; } = NullConfig.NullInstance;
        public string FlightSimulatorPath { get; }
        public string FSEXEVersion { get; }
        public int OverspeedTimeLimit { get; } = 90;
        public string FSUIPCVersionNeeded => "4.950";

        internal FlightSimulatorX(string fsLocation)
        {
            var cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\FSX\FSX.cfg");
            if (File.Exists(cfgPath))
                SimulatorConfig = new FSXConfig(cfgPath);
            else
                SimulatorConfig.ErrorMessage = cfgPath + " NOT FOUND";

            FlightSimulatorPath = fsLocation;
            if (File.Exists(Path.Combine(fsLocation, "fsx.exe")))
                FSEXEVersion = FileVersionInfo.GetVersionInfo(Path.Combine(fsLocation, "fsx.exe")).ProductVersion;
        }

        public bool CheckFSUIPCVersion(Version fsuipc)
            => fsuipc >= new Version(4, 950);
    }

    public sealed class FlightSimulatorX_SE : IFlightSim
    {
        public string Name => "Flight Simulator X: Steam Edition";
        public string ShortName => "FSX:SE";
        public SimConfig SimulatorConfig { get; } = NullConfig.NullInstance;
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
                else
                    SimulatorConfig.ErrorMessage = cfgPath + " NOT FOUND";
            }

            FlightSimulatorPath = fsLocation;
            if (File.Exists(Path.Combine(fsLocation, "fsx.exe")))
                FSEXEVersion = FileVersionInfo.GetVersionInfo(Path.Combine(fsLocation, "fsx.exe")).ProductVersion;

        }

        public bool CheckFSUIPCVersion(Version fsuipc)
            => fsuipc >= new Version(4, 950);
    }

    public sealed class Prepar3Dv1 : IFlightSim
    {
        public string Name => "Prepar3D v1";
        public string ShortName => "P3Dv1";
        public SimConfig SimulatorConfig { get; } = NullConfig.NullInstance;
        public string FlightSimulatorPath { get; }
        public string FSEXEVersion { get; }
        public int OverspeedTimeLimit { get; } = 90;
        public string FSUIPCVersionNeeded => "4.950";

        internal Prepar3Dv1(string fsLocation)
        {
            var cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Lockheed Martin\Prepar3D v1\Prepar3D.cfg");
            if (File.Exists(cfgPath))
                SimulatorConfig = new P3DConfig(cfgPath);
            else
                SimulatorConfig.ErrorMessage = cfgPath + " NOT FOUND";

            FlightSimulatorPath = fsLocation;
            if (File.Exists(Path.Combine(fsLocation, "prepar3d.exe")))
                FSEXEVersion = FileVersionInfo.GetVersionInfo(Path.Combine(fsLocation, "prepar3d.exe")).ProductVersion;

        }

        public bool CheckFSUIPCVersion(Version fsuipc)
            => fsuipc >= new Version(4, 950);
    }

    public sealed class Prepar3Dv2 : IFlightSim
    {
        public string Name => "Prepar3D v2";
        public string ShortName => "P3Dv2";
        public SimConfig SimulatorConfig { get; } = NullConfig.NullInstance;
        public string FlightSimulatorPath { get; }
        public string FSEXEVersion { get; }
        public int OverspeedTimeLimit { get; } = 90;
        public string FSUIPCVersionNeeded => "4.950";

        internal Prepar3Dv2(string fsLocation)
        {
            var cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Lockheed Martin\Prepar3D v2\Prepar3D.cfg");
            if (File.Exists(cfgPath))
                SimulatorConfig = new P3DConfig(cfgPath);
            else
                SimulatorConfig.ErrorMessage = cfgPath + " NOT FOUND";

            FlightSimulatorPath = fsLocation;
            if (File.Exists(Path.Combine(fsLocation, "prepar3d.exe")))
                FSEXEVersion = FileVersionInfo.GetVersionInfo(Path.Combine(fsLocation, "prepar3d.exe")).ProductVersion;
        }

        public bool CheckFSUIPCVersion(Version fsuipc)
            => fsuipc >= new Version(4, 950);
    }

    public sealed class Prepar3Dv3 : IFlightSim
    {
        public string Name => "Prepar3D v3";
        public string ShortName => "P3Dv3";
        public SimConfig SimulatorConfig { get; } = NullConfig.NullInstance;
        public string FlightSimulatorPath { get; }
        public string FSEXEVersion { get; }
        public int OverspeedTimeLimit { get; } = 90;
        public string FSUIPCVersionNeeded => "4.950";

        internal Prepar3Dv3(string fsLocation)
        {
            var cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Lockheed Martin\Prepar3D v3\Prepar3D.cfg");
            if (File.Exists(cfgPath))
                SimulatorConfig = new P3DConfig(cfgPath);
            else
                SimulatorConfig.ErrorMessage = cfgPath + " NOT FOUND";

            FlightSimulatorPath = fsLocation;
            if (File.Exists(Path.Combine(fsLocation, "prepar3d.exe")))
                FSEXEVersion = FileVersionInfo.GetVersionInfo(Path.Combine(fsLocation, "prepar3d.exe")).ProductVersion;
        }

        public bool CheckFSUIPCVersion(Version fsuipc)
            => fsuipc >= new Version(4, 950);
    }

    public sealed class Prepar3Dv4 : IFlightSim
    {
        public string Name => "Prepar3D v4";
        public string ShortName => "P3Dv4";
        public SimConfig SimulatorConfig { get; } = NullConfig.NullInstance;
        public string FlightSimulatorPath { get; }
        public string FSEXEVersion { get; }
        public int OverspeedTimeLimit { get; } = 90;
        public string FSUIPCVersionNeeded => "5.1";

        internal Prepar3Dv4(string fsLocation)
        {
            var cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Lockheed Martin\Prepar3D v4\Prepar3D.cfg");
            if (File.Exists(cfgPath))
                SimulatorConfig = new P3DConfig(cfgPath);
            else
                SimulatorConfig.ErrorMessage = cfgPath + " NOT FOUND";

            FlightSimulatorPath = fsLocation;
            if (File.Exists(Path.Combine(fsLocation, "prepar3d.exe")))
                FSEXEVersion = FileVersionInfo.GetVersionInfo(Path.Combine(fsLocation, "prepar3d.exe")).ProductVersion;
        }

        public bool CheckFSUIPCVersion(Version fsuipc)
            => fsuipc >= new Version(5,100);
    }

    public sealed class Prepar3Dv5 : IFlightSim
    {
        public string Name => "Prepar3D v5";
        public string ShortName => "P3Dv5";
        public SimConfig SimulatorConfig { get; } = NullConfig.NullInstance;
        public string FlightSimulatorPath { get; }
        public string FSEXEVersion { get; }
        public int OverspeedTimeLimit { get; } = 90;
        public string FSUIPCVersionNeeded => "6.0";

        internal Prepar3Dv5(string fsLocation)
        {
            var cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Lockheed Martin\Prepar3D v5\Prepar3D.cfg");
            if (File.Exists(cfgPath))
                SimulatorConfig = new P3DConfig(cfgPath);
            else
                SimulatorConfig.ErrorMessage = cfgPath + " NOT FOUND";

            FlightSimulatorPath = fsLocation;
            if (File.Exists(Path.Combine(fsLocation, "prepar3d.exe")))
                FSEXEVersion = FileVersionInfo.GetVersionInfo(Path.Combine(fsLocation, "prepar3d.exe")).ProductVersion;
        }

        public bool CheckFSUIPCVersion(Version fsuipc)
            => fsuipc >= new Version(6, 0);
    }

    public sealed class FlightSim2020 : IFlightSim
    {
        public string Name => "Microsoft Flight Simulator";
        public string ShortName => "FS2020";
        public SimConfig SimulatorConfig { get; } = NullConfig.NullInstance;
        public string FlightSimulatorPath { get; }
        public string FSEXEVersion { get; }
        public int OverspeedTimeLimit { get; } = 90;
        public string FSUIPCVersionNeeded => "7.0";

        public FlightSim2020(string fsLocation)
        {
            SimulatorConfig = new FS2020Config();
        }
        public bool CheckFSUIPCVersion(Version fsuipc)
        {
            return fsuipc >= new Version(7, 0);
        }
    }


    public sealed class UnknownFlightSimulator : IFlightSim
    {
        public string Name => "Unknown";
        public string ShortName => "Unknown";
        public SimConfig SimulatorConfig { get; } = NullConfig.NullInstance;
        public string FlightSimulatorPath { get; }
        public string FSEXEVersion { get; }
        public int OverspeedTimeLimit { get; } = 0;
        public string FSUIPCVersionNeeded => string.Empty;

        private static readonly Lazy<UnknownFlightSimulator> instance = new Lazy<UnknownFlightSimulator>(() => new UnknownFlightSimulator());
        private UnknownFlightSimulator() { }
        internal static UnknownFlightSimulator Instance => instance.Value;

        public bool CheckFSUIPCVersion(Version fsuipc)
            => fsuipc >= new Version(1,0);
    }

}
