using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.FlightSimulator.Common.Config;
using System.IO;

namespace EW.FlightSimulator.Common.Data
{
    public class FlightSimulator9 : IFlightSim
    {
        public string Name => "Flight Simulator 9";
        public string ShortName => "FS2004";
        public ISimConfig SimulatorConfig { get; } = NullConfig.NullInstance;

        public FlightSimulator9()
        {
            var cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\FS9\FS9.cfg");
            if (File.Exists(cfgPath))
                SimulatorConfig = new FS9Config(cfgPath);
        }

        public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) =>
            new DateTime(year, 1, 1, hour, minute, second).AddDays(doy - 1);
    }

    public class FlightSimulatorX : IFlightSim
    {
        public string Name => "Flight Simulator X";
        public string ShortName => "FSX";
        public ISimConfig SimulatorConfig { get; } = NullConfig.NullInstance;

        public FlightSimulatorX()
        {
            var cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\FSX\FSX.cfg");
            if (File.Exists(cfgPath))
                SimulatorConfig = new FSXConfig(cfgPath);
        }

        public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) =>
            new DateTime(year, month, day, hour, minute, second);
    }

    public class FlightSimulatorX_SE : IFlightSim
    {
        public string Name => "Flight Simulator X: Steam Edition";
        public string ShortName => "FSX:SE";
        public ISimConfig SimulatorConfig { get; } = NullConfig.NullInstance;

        public FlightSimulatorX_SE()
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
        }

        public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) =>
            new DateTime(year, month, day, hour, minute, second);
    }

    public class Prepar3Dv1 : IFlightSim
    {
        public string Name => "Prepar3D v1";
        public string ShortName => "P3Dv1";
        public ISimConfig SimulatorConfig { get; } = NullConfig.NullInstance;

        public Prepar3Dv1()
        {
            var cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Lockheed Martin\Prepar3D v1\Prepar3D.cfg");
            if (File.Exists(cfgPath))
                SimulatorConfig = new P3DConfig(cfgPath);
        }

        public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) =>
            new DateTime(year, month, day, hour, minute, second);
    }

    public class Prepar3Dv2 : IFlightSim
    {
        public string Name => "Prepar3D v2";
        public string ShortName => "P3Dv2";
        public ISimConfig SimulatorConfig { get; } = NullConfig.NullInstance;

        public Prepar3Dv2()
        {
            var cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Lockheed Martin\Prepar3D v2\Prepar3D.cfg");
            if (File.Exists(cfgPath))
                SimulatorConfig = new P3DConfig(cfgPath);
        }

        public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) =>
            new DateTime(year, month, day, hour, minute, second);
    }

    public class Prepar3Dv3 : IFlightSim
    {
        public string Name => "Prepar3D v3";
        public string ShortName => "P3Dv3";
        public ISimConfig SimulatorConfig { get; } = NullConfig.NullInstance;

        public Prepar3Dv3()
        {
            var cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Lockheed Martin\Prepar3D v3\Prepar3D.cfg");
            if (File.Exists(cfgPath))
                SimulatorConfig = new P3DConfig(cfgPath);
        }

        public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) =>
            new DateTime(year, month, day, hour, minute, second);
    }

    public class Prepar3Dv4 : IFlightSim
    {
        public string Name => "Prepar3D v4";
        public string ShortName => "P3Dv4";
        public ISimConfig SimulatorConfig { get; } = NullConfig.NullInstance;

        public Prepar3Dv4()
        {
            var cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Lockheed Martin\Prepar3D v4\Prepar3D.cfg");
            if (File.Exists(cfgPath))
                SimulatorConfig = new P3DConfig(cfgPath);
        }

        public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) =>
            new DateTime(year, month, day, hour, minute, second);
    }

    public class UnknownFlightSimulator : IFlightSim
    {
        public string Name => "Unknown";
        public string ShortName => "Unknown";
        public ISimConfig SimulatorConfig { get; } = NullConfig.NullInstance;

        private static readonly Lazy<UnknownFlightSimulator> instance = new Lazy<UnknownFlightSimulator>(() => new UnknownFlightSimulator());
        private UnknownFlightSimulator() { }
        public static UnknownFlightSimulator Instance => instance.Value;

        public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) =>
            DateTime.MinValue;
    }

}
