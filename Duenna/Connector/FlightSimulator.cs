using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FSUIPC;
using System.Timers;
using System.Threading;
using Duenna.Data;

namespace Duenna.Connector
{
    /// <summary>
    /// Connects to Flight Simulator using FSUIPC Interface
    /// </summary>
    public sealed class FlightSimulator : IFlightSimulator, IDisposable
    {
        #region OFFSETS
        Offset<int> ofcurrentGA                 = new Offset<int>("~monitor", 0x0020); // READ ONLY
        Offset<byte> ofSecond                   = new Offset<byte>("~monitor", 0x023A); //RW
        Offset<byte> ofZuluHour                 = new Offset<byte>("~monitor", 0x023B); //RW
        Offset<byte> ofZuluMinute               = new Offset<byte>("~monitor", 0x023C); //RW
        Offset<byte> ofzuluDay                  = new Offset<byte>("~monitor", 0x023D); // READ ONLY / FSX ONLY
        Offset<ushort> ofdayOfYear              = new Offset<ushort>("~monitor", 0x023E); // RW
        Offset<ushort> ofzuluYear               = new Offset<ushort>("~monitor", 0x0240); // RW
        Offset<byte> ofzuluMonth                = new Offset<byte>("~monitor", 0x0242);  // READ ONLY / FSX ONLY
        Offset<byte> ofzuluDayofWeek            = new Offset<byte>("~monitor", 0x0243); // READ ONLY // FSX ONLY
        Offset<byte> oflocalMonth               = new Offset<byte>("~monitor", 0x0244); // READ ONLY / FSX ONLY
        Offset<byte> oflocalDayofMonth          = new Offset<byte>("~monitor", 0x0245); //READ ONLY / FSX ONLY
        Offset<short> oftimeOffset              = new Offset<short>("~monitor", 0x0246); // RW
        Offset<ushort> ofseason                 = new Offset<ushort>("~monitor", 0x0248); // RW
        Offset<short> ofpaused                  = new Offset<short>("~monitor", 0x0264); // READ ONLY
        Offset<short> ofcurrentMagVar           = new Offset<short>("~monitor", 0x02A0); // READ ONLY
        Offset<int> ofcurrentGS                 = new Offset<int>("~monitor", 0x02B4);  // READ ONLY
        Offset<int> ofcurrentTAS                = new Offset<int>("~monitor", 0x02B8);  // READ ONLY
        Offset<int> ofcurrentIAS                = new Offset<int>("~monitor", 0x02BC);  // READ ONLY
        Offset<uint> ofcurrentBPA               = new Offset<uint>("~monitor", 0x02C4); // READ ONLY
        Offset<int> ofcurrentVS                 = new Offset<int>("~monitor", 0x02C8);  // READ ONLY
        Offset<ushort> ofaltimeterSetting       = new Offset<ushort>("~monitor", 0x0330);  // RW
        Offset<short> ofonGround                = new Offset<short>("~monitor", 0x0366); // READ ONLY
        Offset<byte> ofstallWarning             = new Offset<byte>("~monitor", 0x036C);  // READ ONLY
        Offset<byte> ofoverspeed                = new Offset<byte>("~monitor", 0x036D);  // READ ONLY
        Offset<ushort> ofreliability            = new Offset<ushort>("~monitor", 0x0372); // RW
        Offset<long> ofcurrentLatitude          = new Offset<long>("~monitor", 0x0560);  // RW
        Offset<long> ofcurrentLongitude         = new Offset<long>("~monitor", 0x0568); // RW
        Offset<long> ofcurrentAltitude          = new Offset<long>("~monitor", 0x0570); // RW
        Offset<int> ofcurrentPitch              = new Offset<int>("~monitor", 0x0578);  // RW
        Offset<int> ofcurrentBank               = new Offset<int>("~monitor", 0x057C); // RW
        Offset<uint> ofcurrentHDG               = new Offset<uint>("~monitor", 0x0580);  // RW
        Offset<ushort> ofslew                   = new Offset<ushort>("~monitor", 0x05DC); // RW
        Offset<byte> ofengineType               = new Offset<byte>("~monitor", 0x0609); // READ ONLY
        Offset<uint> ofapAvail                  = new Offset<uint>("~monitor", 0x0764);
        Offset<uint> ofapMaster                 = new Offset<uint>("~ap", 0x07BC);
        Offset<ushort> ofcrashDetection         = new Offset<ushort>("~monitor", 0x0830); // RW
        Offset<byte> ofcrashDetectionFSX        = new Offset<byte>("~monitor", 0x0832); // READ ONLY
        Offset<short> ofcrashed                 = new Offset<short>("~monitor", 0x0840); // READ ONLY
        Offset<short> ofengineCount             = new Offset<short>("~monitor", 0x0AEC);  // READ ONLY
        Offset<short> ofsimulationRate          = new Offset<short>("~monitor", 0x0C1A); // RW
        Offset<ushort> ofrealism                = new Offset<ushort>("~monitor", 0x0C44); // RW
        Offset<short> ofvisibility              = new Offset<short>("~monitor", 0x0E8A); // Statute Miles
        Offset<short> ofoat                     = new Offset<short>("~monitor", 0x0E8C); // Centigrade
        Offset<short> ofdewPoint                = new Offset<short>("~monitor", 0x0E8E); // Centigrade
        Offset<ushort> ofwindSpeed              = new Offset<ushort>("~monitor", 0x0E90); // knots
        Offset<ushort> ofwindDirection          = new Offset<ushort>("~monitor", 0x0E92); // degrees MAG for surface layer, degrees TRUE for others
        Offset<ushort> ofcloudBase              = new Offset<ushort>("~monitor", 0x0EA4); // Metres
        Offset<ushort> ofcloudCover             = new Offset<ushort>("~monitor", 0x0EA6); // Oktas of 65535
        Offset<ushort> ofpressure               = new Offset<ushort>("~monitor", 0x0EC6); // millibars
        Offset<ushort> ofsurfaceTurbuluence     = new Offset<ushort>("~monitor", 0x0F76);  // 0 - 255 scale, 0 none - 255 severe
        Offset<ushort> ofsurfaceGusts           = new Offset<ushort>("~monitor", 0x0F78);  // knots
        Offset<byte> oftod                      = new Offset<byte>("~monitor", 0x115E); // READ ONLY
        Offset<uint> ofcurrentMach              = new Offset<uint>("~monitor", 0x11C6); // READ ONLY
        Offset<byte> ofairportNameDisplay       = new Offset<byte>("~monitor", 0x305D); // READ ONLY
        Offset<byte> ofSimSpecificVersion       = new Offset<byte>("~initial", 0x3124);
        Offset<ushort> ofairFileChange          = new Offset<ushort>("~monitor", 0x32FC); // RW
        Offset<ushort> ofSimVersion             = new Offset<ushort>("~initial", 0x3308);
        Offset<byte> ofready                    = new Offset<byte>("~monitor", 0x3364); // READ ONLY
        Offset<byte> ofpausedInMenu             = new Offset<byte>("~monitor", 0x3365); // READ ONLY
        Offset<double> ofcurrentPressureAlt     = new Offset<double>("~monitor", 0x34B0); // READ ONLY
        Offset<string> ofairFile                = new Offset<string>("~monitor", 0x3C00, 256); //READ ONLY
        Offset<string> ofaircraftName           = new Offset<string>("~monitor", 0x3D00, 256); // READ ONLY
        Offset<string> ofFSLocation             = new Offset<string>("~initial", 0x3E00, 256);
        #endregion

        System.Timers.Timer timer;
        int syncObject;

        Random rnd = new Random();

        public FlightSimVersion FSVersion { get; private set; }

        public FlightSimulator() : this(50)
        { }

        public FlightSimulator(double pollingInterval)
        {
            timer = new System.Timers.Timer(pollingInterval) { AutoReset = true };
            timer.Elapsed += Timer_Elapsed;
        }

        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            int sync = Interlocked.CompareExchange(ref syncObject, 1, 0);
            if (sync == 0)
            {
                FSUIPCConnection.Process("~monitor");
                syncObject = 0;
            }
        }

        public void Open()
        {
            try
            {
                FSUIPCConnection.Open();
                timer.Start();
            }
            catch (FSUIPCException ex)
            {
                throw new FlightSimulatorException("Error Connecting to Flight Simulator", ex);
            }
        }

        public void Close()
        {
            timer.Stop();

            while(Interlocked.CompareExchange(ref syncObject, -1, 0) != 0)
            {
                Thread.Sleep(1);
            }
        }

        public void Dispose()
        {
            FSUIPCConnection.DeleteGroup("~initial");
            FSUIPCConnection.DeleteGroup("~monitor");
            throw new NotImplementedException();
        }
        
    }
}
