using EW.Duenna;
using EW.Duenna.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Duenna.WPF.Design
{
    class DesignMonitor : IMonitor
    {
        public event EventHandler<MonitorEventArgs> DataReceived;
        public event EventHandler<ValidationEventArgs> ValidationReceived;

        public void AddTracker(ITracker tracker)
        {
            throw new NotImplementedException();
        }

        public void DropBaton()
        {
            throw new NotImplementedException();
        }

        public void ResetBaton()
        {
            throw new NotImplementedException();
        }

        public void SetAutoBaton(bool autobaton)
        {
            throw new NotImplementedException();
        }

        public void SetDisableAutopilot(bool disable)
        {
            throw new NotImplementedException();
        }

        public void Start()
        {
            throw new NotImplementedException();
        }

        public void Stop()
        {
            throw new NotImplementedException();
        }

        public void TakeBaton()
        {
            throw new NotImplementedException();
        }
    }
}
