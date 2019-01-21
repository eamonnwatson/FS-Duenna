using EW.FlightSimulator.Common.Interfaces;
using System;

namespace EW.Duenna.Interfaces
{
    public interface IMonitor
    {
        event EventHandler<MonitorEventArgs> DataReceived;
        event EventHandler<ValidationEventArgs> ValidationReceived;
        event EventHandler AutoBatonDisarmed;

        void AddDelegate(Action delegateMethod);
        void AddTracker(ITracker tracker);
        void AttachLogger(ILogger logger);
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