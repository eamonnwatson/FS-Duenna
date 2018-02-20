using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna
{
    public class MonitorEventArgs : EventArgs
    {
        public MonitorData Data { get; }

        public MonitorEventArgs(MonitorData data)
        {
            Data = data;
        }
    }
    
}
