using EW.FlightSimulator.Common.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna
{
    interface IState
    {
        void UpdateConfiguration(DuennaConfiguration config);
        Tuple<IState, MonitorData> ProcessData(SimulatorData data);
    }
}
