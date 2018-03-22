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
        public bool EnableFlightTracking { get; set; }
        public bool PrivateTracking { get; set; }
        public string TrackingUsername { get; set; }
        public string TrackingPassword { get; set; }
        public string TrackingEventHash { get; set; }
        public string TrackingEventName { get; set; }
        public string TrackingTeam { get; set; }
    }
}
