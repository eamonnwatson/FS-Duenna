using EW.FlightSimulator.Common.Data;

namespace EW.FlightSimulator.Common.Export
{
    public interface IFSExport
    {
        void LogData(FSData data);
        void SaveLog();
    }
}