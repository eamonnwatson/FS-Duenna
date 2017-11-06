using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Connector
{
    struct FSUIPCFSVersion
    {
        private ushort simversion;
        private byte simspecific;

        public FSUIPCFSVersion(ushort version, byte specific)
        {
            simversion = version;
            simspecific = specific;
        }
    }
}
