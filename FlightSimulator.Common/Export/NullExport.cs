using EW.FlightSimulator.Common.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Export
{
    internal class NullExport : IFSExport
    {
        public static NullExport Instance => instance.Value;

        private static readonly Lazy<NullExport> instance = new Lazy<NullExport>(() => new NullExport());

        static NullExport() { }

        public void LogData(FSData data)
        { }

        public void SaveLog()
        { }
    }
}
