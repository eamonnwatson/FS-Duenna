using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Enums;
using EW.FlightSimulator.Common.Units;
using FSUIPC;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Timers;

namespace EW.FlightSimulator.Common.Connector
{
    /// <summary>
    /// Connects to Flight Simulator using FSUIPC Interface
    /// </summary>
    public sealed class FSUIPCConnector : IFlightSimulator, IDisposable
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
        Offset<uint> ofMonitorAP                = new Offset<uint>("~monitor", 0x07BC);
        Offset<uint> ofSetAP                    = new Offset<uint>("~ap", 0x07BC);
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

        private readonly System.Timers.Timer timer;
        private int syncObject;
        private PayloadServices payload;
        private Statistics stats;
        private Version fsuipcVersion;
        private string fsuipcVersionString;
        private List<FlightSimulatorException> exceptionList;
        private bool errorOccured;
        private DateTime errorStarted;
        private FlightSimFactory factory = new FlightSimFactory();

        /// <summary>
        /// When Simulator data has been retrieved, this event is called.
        /// </summary>
        public event EventHandler<SimEventArgs> SimulatorDataReceived;

        /// <summary>
        /// When a simulator error has been retreived, this event is called.
        /// </summary>
        public event EventHandler<SimErrorArgs> SimulatorError;
        
        /// <summary>
        /// The Version of Flight simulator currently connected to.  Will return UNKNOWN if not connected.
        /// </summary>
        public FlightSimVersion FSVersion { get; private set; }

        /// <summary>
        /// The Path of Flight Simulator currently connected to.
        /// </summary>
        public string FlightSimulatorPath { get; private set; }

        /// <summary>
        /// Creates new instance of Flight Simulator Connector with default polling time of 50 ms
        /// </summary>
        public FSUIPCConnector() : this(50)
        { }

        /// <summary>
        /// Creates new instance of flight simulator connector.
        /// </summary>
        /// <param name="pollingInterval">Custom polling interval in milliseconds</param>
        public FSUIPCConnector(double pollingInterval)
        {
            timer = new System.Timers.Timer(pollingInterval) { AutoReset = true };
            timer.Elapsed += Timer_Elapsed;
        }

        /// <summary>
        /// Opens connection to Flight Simulator and starts polling data.
        /// Note: Polling occurs on the thread pool.  If error occurs during polling a Simulator Error event is raised.
        /// </summary>
        /// <exception cref="FlightSimulatorException">Connection Error, polling will not run</exception>
        public void Open()
        {
            exceptionList = new List<FlightSimulatorException>();
            errorOccured = false;
            errorStarted = default(DateTime);

            try
            {
                FSUIPCConnection.Open();
                FSUIPCConnection.Process("~initial");

                //var fsuipcfsVersion = new FSUIPCFSVersion(ofSimVersion.Value, ofSimSpecificVersion.Value);

                FSVersion = GetSimVersion(ofSimVersion.Value, ofSimSpecificVersion.Value);
                FlightSimulatorPath = ofFSLocation.Value;

                payload = FSUIPCConnection.PayloadServices;
                stats = FSUIPCConnection.Statistics;

                fsuipcVersion = new Version(FSUIPCConnection.FSUIPCVersion.Major, FSUIPCConnection.FSUIPCVersion.Minor, FSUIPCConnection.FSUIPCVersion.Build);
                fsuipcVersionString = FSUIPCConnection.FSUIPCVersion.ToString();

                if (FSVersion == FlightSimVersion.UNKNOWN)
                {
                    throw new FlightSimulatorException($"Unknown Flight Simulator. Offset 3308 = {ofSimVersion.Value}, Offset 3124 = {ofSimSpecificVersion.Value}");
                }

                timer.Start();
            }
            catch (FSUIPCException ex)
            {
                throw new FlightSimulatorException("Error Connecting to Flight Simulator", ex);
            }
        }

        /// <summary>
        /// Closes connection to flight simulator.  Stops polling data.
        /// </summary>
        public void Close()
        {
            timer.Stop();

            while(Interlocked.CompareExchange(ref syncObject, -1, 0) != 0)
            {
                Thread.Sleep(1);
            }

            if (FSUIPCConnection.IsConnectionOpen())
                FSUIPCConnection.Close();
        }

        /// <summary>
        /// Releases resources consumed by the connector.
        /// Please use this only when quitting application as FSUIPC connection is not garbage collected.
        /// </summary>
        public void Dispose()
        {
            if (timer.Enabled)
                Close();

            FSUIPCConnection.DeleteGroup("~initial");
            FSUIPCConnection.DeleteGroup("~monitor");
            FSUIPCConnection.DeleteGroup("~ap");

            payload = null;
            stats = null;

            timer.Dispose();

        }

        /// <summary>
        /// Toggles the Aircraft Autopilot
        /// </summary>
        /// <param name="value">True to turn on, false to turn off</param>
        /// <exception cref="FlightSimulatorException">An Error occured setting value</exception>
        public void SetAutopilot(bool value)
        {
            ofSetAP.Value = value ? (uint)1 : 0;
            try
            {
                FSUIPCConnection.Process("~ap");
            }
            catch (FSUIPCException ex)
            {
                var fsEX = new FlightSimulatorException("Error occured setting Autopilot Value", ex);
                exceptionList.Add(fsEX);
                throw fsEX;
            }
        }
        
        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            // Make sure this routine is only ever entered by one thread.  If this routine hasn't completed when it runs again it will be skipped
            // by subsequent threads until this one has completed.
            int sync = Interlocked.CompareExchange(ref syncObject, 1, 0);
            if (sync == 0)
            {
                try
                {
                    // Gets simulator data and will fire the event that the data has been received.
                    var simData = GetSimulatorData();
                    var eventargs = new SimEventArgs(simData);
                    SimulatorDataReceived?.Invoke(this, eventargs);
                    if (errorOccured)
                    {
                        // if there was an error in the last go around but none in this go around it will reset the error flag.
                        errorOccured = false;
                        errorStarted = default(DateTime);
                    }
                }
                catch (FlightSimulatorException ex)
                {
                    // An error has occured retrieving data from flight simulator.
                    if (!errorOccured)
                    {
                        //  There was no error in the last go around, so notate that an error occured and fire off the error event.
                        errorOccured = true;
                        errorStarted = DateTime.UtcNow;
                        exceptionList.Add(ex);
                        SimulatorError?.Invoke(this, new SimErrorArgs(ex));
                    }
                    else
                    {
                        // There was an error in the last go around, so we are to assume the error is still occuring.
                        try
                        {
                            // Assume the error was possibly a lost connection and try to see if connection has been lost and if so, try to reconnect.
                            if (!FSUIPCConnection.IsConnectionOpen())
                                FSUIPCConnection.Open();
                        }
                        catch (Exception)
                        { }

                        if (errorStarted <= DateTime.UtcNow.AddSeconds(-30))
                        {
                            // 30 seconds has expired since the error started and still occuring, time to give up the ghost
                            // close connection, invoke final error event and stop timer.  This will STOP all data collection until another 
                            // open command is called.
                            Close();
                            var newEX = new FlightSimulatorException("Connection Lost");
                            SimulatorError?.Invoke(this, new SimErrorArgs(newEX));
                        }
                    }
                }
                syncObject = 0;
            }
        }

        private SimulatorData GetSimulatorData()
        {
            var sw = new Stopwatch();
            sw.Start();

            try
            {
                FSUIPCConnection.Process("~monitor");
            }
            catch (FSUIPCException ex)
            {
                throw new FlightSimulatorException("An Error occured processing the data", ex);
            }

            var values = new Dictionary<string, object>();

            var dtZulu = GetDateTimeZulu(FSVersion, ofzuluYear.Value, ofzuluMonth.Value, ofzuluDay.Value, ofZuluHour.Value, ofZuluMinute.Value, ofSecond.Value, ofdayOfYear.Value);
            var dtLocal = dtZulu.AddMinutes(-oftimeOffset.Value);
            var tod = GetTimeOfDay(FSVersion, oftod.Value, dtLocal);

            var builder = new SimDataBuilder(FSVersion);

            var data = builder
                .AddFSUIPCData(fsuipcVersion, fsuipcVersionString, FSUIPCConnection.DLLVersion, FSUIPCConnection.IsConnectedToWideClient)
                .AddTimeData(dtZulu, dtLocal, tod, (Season)ofseason.Value)
                .AddSimulatorData(ofpaused.Value.IsTrue(), ofslew.Value.IsTrue(), ofready.Value.IsTrue(), ofcrashed.Value.IsTrue(), Convert.ToInt16(ofsimulationRate.Value / 256), ofairportNameDisplay.Value)
                .AddAircraft(ofaircraftName.Value, ofairFile.Value, ofairFileChange.Value, ofonGround.Value.IsTrue(), ofstallWarning.Value.IsTrue(), ofoverspeed.Value.IsTrue())
                .AddPosition(new Latitude(ofcurrentLatitude.Value), new Longitude(ofcurrentLongitude.Value), Altitude.FromMetres(ofcurrentGA.Value / 256D), Altitude.FromMetres(ofcurrentAltitude.Value / (65536D * 65536D)), Altitude.FromMetres(ofcurrentPressureAlt.Value))
                .AddSpeeds(Velocity.FromMetresPS(ofcurrentGS.Value / 65536D), ofcurrentTAS.Value / 128D, ofcurrentIAS.Value / 128D, ofcurrentBPA.Value / 128D, Velocity.FromMetresPS(ofcurrentVS.Value / 256D), Velocity.FromMach(ofcurrentMach.Value / 20480D))
                .AddOrientation(ofcurrentHDG.Value * 360D / (65536D * 65536D), ofcurrentMagVar.Value * 360D / 65536D, ofcurrentPitch.Value * 360D / (65536D * 65536D), ofcurrentBank.Value * 360D / (65536D * 65536D))
                .AddEngines(ofengineCount.Value, (EngineType)ofengineType.Value)
                .AddWeights(Mass.FromKilograms(payload.FuelWeightKgs), Mass.FromKilograms(payload.AircraftWeightKgs))
                .AddAutopilot(ofapAvail.Value.IsTrue(), ofMonitorAP.Value.IsTrue())
                .AddWinds(ofwindSpeed.Value, ofwindDirection.Value * 360D / 65536D, ofsurfaceTurbuluence.Value / 255D, ofsurfaceGusts.Value)
                .AddClouds(Convert.ToUInt16(ofcloudCover.Value / 8192D), GetCloudOktaFromInt(Convert.ToUInt16(ofcloudCover.Value / 8192D)), Altitude.FromMetres(ofcloudBase.Value), Distance.FromStatuteMiles(ofvisibility.Value / 100D))
                .AddTemperature(ofoat.Value / 256D, ofdewPoint.Value / 256D)
                .AddPressure(Pressure.FromHectopascals(ofpressure.Value / 16D))
                .Build(sw.ElapsedMilliseconds);

            sw.Stop();

            return data;
            
        }

        private CloudOkta GetCloudOktaFromInt(ushort oktas)
        {
            switch (oktas)
            {
                case 0: return CloudOkta.SKC;
                case 1:
                case 2: return CloudOkta.FEW;
                case 3:
                case 4: return CloudOkta.SCT;
                case 5:
                case 6:
                case 7: return CloudOkta.BKN;
                case 8: return CloudOkta.OVC;
            }
            return CloudOkta.SKC;
        }

        private TimeofDay GetTimeOfDay(FlightSimVersion fSVersion, byte tod, DateTime dtLocal)
        {
            switch (tod)
            {
                case 0: return TimeofDay.DAWN;
                case 1: return TimeofDay.DAY;
                case 2:
                    if (fSVersion == FlightSimVersion.FS9 && dtLocal.Hour <= 12) return TimeofDay.DAWN;
                    return TimeofDay.DUSK;
                case 3: case 4: default: return TimeofDay.NIGHT;
            }

        }

        private DateTime GetDateTimeZulu(FlightSimVersion fSVersion, ushort year, byte month, byte day, byte hour, byte minute, byte second, ushort doy)
        {
            return FSVersion == FlightSimVersion.FS9 ?
                new DateTime(year, 1, 1, hour, minute, second).AddDays(doy - 1) :
                new DateTime(year, month, day, hour, minute, second);
        }

        private FlightSimVersion GetSimVersion(ushort simVersion, byte simSpecificVersion)
        {
            switch (simVersion)
            {
                case 7:
                    return FlightSimVersion.FS9;
                case 8:
                    if (simSpecificVersion < 10)
                        return FlightSimVersion.FSX;
                    else
                        return FlightSimVersion.FSX_SE;
                case 9:
                    return FlightSimVersion.P3Dv1;
                case 10:
                    if (simSpecificVersion.Between(30, 39))
                        return FlightSimVersion.P3Dv3;
                    else if (simSpecificVersion.Between(20, 29))
                        return FlightSimVersion.P3Dv2;
                    else
                        return FlightSimVersion.UNKNOWN;
                case 12:
                    if (simSpecificVersion.Between(40, 49))
                        return FlightSimVersion.P3Dv4;
                    else
                        return FlightSimVersion.UNKNOWN;
                default:
                    return FlightSimVersion.UNKNOWN;
            }
        }

        private void PopulateFactory()
        {
            
        }
    }
}
