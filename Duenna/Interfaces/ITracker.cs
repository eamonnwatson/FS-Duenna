using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;
using System.Threading.Tasks;

namespace EW.Duenna.Interfaces
{
    public interface ITracker
    {
        Task SendTrackingPointAsync(FSData data);
        Task<string> StartTrackingAsync(FSData data, Airport closest);
        Task StopTrackingAsync(FSData data, Airport closest, FlightStatus status);
    }
}
