using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Config
{
    public class NullConfig : ISimConfig
    {
        public Config AllowEngineDamage => Config.NullConfig;
        public Config CrashDetection => Config.NullConfig;
        public Config CrashTolerance => Config.NullConfig;
        public bool FileExists => false;
        public Config General => Config.NullConfig;
        public bool IsError => false;
        public bool IsValid => false;
        public DateTime LastUpdated => DateTime.MinValue;
        public string Message => string.Empty;
        public Config StressDamage => Config.NullConfig;
        public Config UnlimitedFuel => Config.NullConfig;
        public static NullConfig NullInstance => instance.Value;

        private static readonly Lazy<NullConfig> instance = new Lazy<NullConfig>(() => new NullConfig());

        static NullConfig()
        { }
        public void Parse()
        { }
    }
}
