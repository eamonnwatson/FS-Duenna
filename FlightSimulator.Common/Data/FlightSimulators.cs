using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Data
{
    public class FlightSimulator9 : IFlightSim
    {
        public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) =>
            new DateTime(year, 1, 1, hour, minute, second).AddDays(doy - 1);
    }

    public class FlightSimulatorX : IFlightSim
    {
        public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) =>
            new DateTime(year, month, day, hour, minute, second);
    }

    public class FlightSimulatorX_SE : IFlightSim
    {
        public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) =>
            new DateTime(year, month, day, hour, minute, second);
    }

    public class Prepar3Dv1 : IFlightSim
    {
        public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) =>
            new DateTime(year, month, day, hour, minute, second);
    }

    public class Prepar3Dv2 : IFlightSim
    {
        public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) =>
            new DateTime(year, month, day, hour, minute, second);
    }

    public class Prepar3Dv3 : IFlightSim
    {
        public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) =>
            new DateTime(year, month, day, hour, minute, second);
    }

    public class Prepar3Dv4 : IFlightSim
    {
        public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) =>
            new DateTime(year, month, day, hour, minute, second);
    }

    public class UnknownFlightSimulator : IFlightSim
    {
        private static readonly Lazy<UnknownFlightSimulator> instance = new Lazy<UnknownFlightSimulator>(() => new UnknownFlightSimulator());
        private UnknownFlightSimulator() { }
        public static UnknownFlightSimulator Instance => instance.Value;

        public DateTime GetDateTime(ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy) =>
            DateTime.MinValue;
    }

}
