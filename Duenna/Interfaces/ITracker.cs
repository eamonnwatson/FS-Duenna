using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Data;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna.Interfaces
{
    public interface ITracker
    {
        Task SendTrackingPointAsync(FSData data);
        Task<string> StartTrackingAsync(FSData data, Airport closest);
        Task StopTrackingAysnc(FSData data, Airport closest, FlightStatus status);
    }
}
