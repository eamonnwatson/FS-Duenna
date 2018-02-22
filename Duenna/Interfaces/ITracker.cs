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
        Task SendTrackingPoint(FSData data);
        Task SendValidationImageAsync(Image image);
        Task SendValidationTextAsync(Image image);
        Task StartTrackingAsync(FSData data);
        Task StopTrackingAysnc(FSData data, FlightStatus status);
    }
}
