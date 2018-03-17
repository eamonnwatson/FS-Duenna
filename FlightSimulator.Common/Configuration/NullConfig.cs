using EW.FlightSimulator.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Configuration
{
    //class NullConfig : ISimConfig
    //{
    //    public Config AllowEngineDamage => Config.NullConfig;
    //    public Config CrashDetection => Config.NullConfig;
    //    public Config CrashTolerance => Config.NullConfig;
    //    public bool FileExists => false;
    //    public Config General => Config.NullConfig;
    //    public bool IsError => false;
    //    public bool IsValid => false;
    //    public DateTime LastUpdated => DateTime.MinValue;
    //    public string ErrorMessage => "Unable to find simulator configuration file";
    //    public ConfigMessage Message => new ConfigMessage();
    //    public Config StressDamage => Config.NullConfig;
    //    public Config UnlimitedFuel => Config.NullConfig;
    //    public static NullConfig NullInstance => instance.Value;
    //    public FileInfo ConfigFile => null;

    //    private static readonly Lazy<NullConfig> instance = new Lazy<NullConfig>(() => new NullConfig());

    //    static NullConfig()
    //    { }

    //    public NullConfig(string location) : base(location)
    //    {
    //    }

    //    public void Parse(bool force = false)
    //    { }
    //}
}
