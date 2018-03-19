using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Duenna.WPF.Model
{
    [Serializable]
    public class SettingsModal
    {
        public bool ConnectAutomatically { get; set; }
        public bool VerboseLogging { get; set; }
        public string FileOutputLocation { get; set; }
    }
}
