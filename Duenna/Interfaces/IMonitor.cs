using System;

namespace EW.Duenna.Interfaces
{
    public interface IMonitor
    {
        event EventHandler<MonitorEventArgs> DataReceived;
        event EventHandler<ValidationEventArgs> ValidationReceived;

        void AddTracker(ITracker tracker);
        void DropBaton();
        void ResetBaton();
        void SetAutoBaton(bool autobaton);
        void SetDisableAutopilot(bool disable);
        void TopUpFuel();
        void SyncDateTime();
        void Start();
        void Stop();
        void TakeBaton();
    }
}