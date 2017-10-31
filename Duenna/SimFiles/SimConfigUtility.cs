using EW.FlightSimulator.Common.Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna.SimFiles
{
    class SimConfigUtility
    {
        public ISimConfig GetConfig(FlightSimVersion version, string location)
        {
            string cfgPath = string.Empty;

            switch (version)
            {
                case FlightSimVersion.FS9:
                    if (!string.IsNullOrWhiteSpace(location) && File.Exists(location)) return new FS9Config(location);
                    cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\FS9\FS9.cfg");
                    if (File.Exists(cfgPath)) return new FS9Config(cfgPath);
                    break;
                case FlightSimVersion.FSX:
                    if (!string.IsNullOrWhiteSpace(location) && File.Exists(location)) return new FSXConfig(location);
                    cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\FSX\FSX.cfg");
                    if (File.Exists(cfgPath)) return new FSXConfig(cfgPath);
                    break;
                case FlightSimVersion.FSX_SE:
                    if (!string.IsNullOrWhiteSpace(location) && File.Exists(location)) return new FSXConfig(location);
                    cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\FSX-SE\FSX_SE.cfg");
                    if (File.Exists(cfgPath)) return new FSXConfig(cfgPath);
                    cfgPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Microsoft\FSX\FSX.cfg");
                    if (File.Exists(cfgPath)) return new FSXConfig(cfgPath);
                    break;
                case FlightSimVersion.P3Dv1:
                    break;
                case FlightSimVersion.P3Dv2:
                    break;
                case FlightSimVersion.P3Dv3:
                    break;
                case FlightSimVersion.P3Dv4:
                    break;
                case FlightSimVersion.UNKNOWN:
                default:
                    break;
            }

            return null;
        }
    }
}
