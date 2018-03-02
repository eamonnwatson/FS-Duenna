using EW.Duenna;
using EW.Duenna.Interfaces;
using EW.FlightSimulator.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Duenna.WPF.Design
{
    public class DesignMonitor : IMonitor
    {

#pragma warning disable 67
        public event EventHandler<MonitorEventArgs> DataReceived;
        public event EventHandler<ValidationEventArgs> ValidationReceived;
        public event EventHandler AutoBatonDisarmed;
#pragma warning restore 67

        public DesignMonitor()
        {
        }

        public void AddTracker(ITracker tracker)
        {
        }

        public void DropBaton()
        {
        }

        public void ResetBaton()
        {
        }

        public void SetAutoBaton(bool autobaton)
        {
        }

        public void SetDisableAutopilot(bool disable)
        {
        }

        public void Start()
        {
        }

        public void Stop()
        {
        }

        public void SyncDateTime()
        {
        }

        public void TakeBaton()
        {
        }

        public void TopUpFuel()
        {
        }

        public void AttachLogger(ILogger logger)
        {
            
        }
    }
}
