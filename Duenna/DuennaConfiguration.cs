using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna
{
    public class DuennaConfiguration
    {
        public bool AutoBaton { get; set; }
        public bool BatonWingman { get; set; }
        public bool AutopilotStatus { get; set; }
        public bool ConnectAutomatically { get; set; }
        public string OverrideFSPath { get; set; }
        public string OverrideConfigPath { get; set; }
    }
}
