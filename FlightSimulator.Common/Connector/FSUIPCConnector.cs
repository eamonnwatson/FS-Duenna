using EW.FlightSimulator.Common.Builders;
using EW.FlightSimulator.Common.Configuration;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Enums;
using EW.FlightSimulator.Common.Export;
using EW.FlightSimulator.Common.Interfaces;
using EW.FlightSimulator.Common.Units;
using FSUIPC;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;

namespace EW.FlightSimulator.Common.Connector
{
    /// <summary>
    /// Connects to Flight Simulator using FSUIPC Interface
    /// </summary>
    public sealed class FSUIPCConnector : IFlightSimConnector, IDisposable
    {
        #region OFFSETS
        Offset<int> ofcurrentGA                 = new Offset<int>("~monitor", 0x0020); // READ ONLY                 - Ground elevation (in metres * 256)
        //Offset<byte> ofSecond                   = new Offset<byte>("~monitor", 0x023A); //RW                        - Clock Sec 0-59
        //Offset<byte> ofZuluHour                 = new Offset<byte>("~monitor", 0x023B); //RW                        - Zulu Hour 0-23
        //Offset<byte> ofZuluMinute               = new Offset<byte>("~monitor", 0x023C); //RW                        - Zulu Minute 0-59
        //Offset<byte> ofzuluDay                  = new Offset<byte>("~monitor", 0x023D); // READ ONLY / FSX ONLY     - Zulu day of month (FSX only) Counts from 1 not 0
        //Offset<ushort> ofdayOfYear              = new Offset<ushort>("~monitor", 0x023E); // RW                     - Day of year Counts from 1 not 0
        //Offset<ushort> ofzuluYear               = new Offset<ushort>("~monitor", 0x0240); // RW                     - Zulu Year
        //Offset<byte> ofzuluMonth                = new Offset<byte>("~monitor", 0x0242);  // READ ONLY / FSX ONLY    - Zulu month of year (FSX only)
        //Offset<byte> ofzuluDayofWeek            = new Offset<byte>("~monitor", 0x0243); // READ ONLY // FSX ONLY    - Zulu day of week (FSX only)
        //Offset<byte> oflocalMonth               = new Offset<byte>("~monitor", 0x0244); // READ ONLY / FSX ONLY     - Local month of year (FSX only)
        //Offset<byte> oflocalDayofMonth          = new Offset<byte>("~monitor", 0x0245); //READ ONLY / FSX ONLY      - Local day of month (FSX only)
        Offset<short> oftimeOffset              = new Offset<short>("~monitor", 0x0246); // RW                      - Time Zone offset to Zulu (minutes) (#/60) (Determines local time from Zulu and aircraft position (+ve=behind Zulu, -ve=ahead))
        Offset<ushort> ofseason                 = new Offset<ushort>("~monitor", 0x0248); // RW                     - Season (0=winter, 1=spring, 2=summer, 3=fall)
        Offset<short> ofpaused                  = new Offset<short>("~monitor", 0x0264); // READ ONLY               - Pause flag (0=Running, 1=Paused)
        Offset<short> ofcurrentMagVar           = new Offset<short>("~monitor", 0x02A0); // READ ONLY               - MagVar (#*360/65536) (-ve is West, +ve East. Convert Mag to True by adding this, True to Mag by subracting it.)
        Offset<int> ofcurrentGS                 = new Offset<int>("~monitor", 0x02B4);  // READ ONLY                - Ground Speed (#*3600/65536/1852) ((Metres/sec) * 65536. Not valid in Slew mode! Expression shown converts this to knots, i.e. knots = (#/65536) * (3600/1852))
        Offset<int> ofcurrentTAS                = new Offset<int>("~monitor", 0x02B8);  // READ ONLY                - True Air Speed (#/128) (Knots * 128)
        Offset<int> ofcurrentIAS                = new Offset<int>("~monitor", 0x02BC);  // READ ONLY                - Indicated Air Speed (#/128) (Knots * 128)
        Offset<uint> ofcurrentBPA               = new Offset<uint>("~monitor", 0x02C4); // READ ONLY                - Barber pole airspeed (#/128) (Knots * 128)
        Offset<int> ofcurrentVS                 = new Offset<int>("~monitor", 0x02C8);  // READ ONLY                - Vertical speed (#*60*3.28084/256) (VSI / 256 = VS per sec (in meters))
        //Offset<ushort> ofaltimeterSetting       = new Offset<ushort>("~monitor", 0x0330);  // RW                    - Altimeter setting (mb) (#/16) (millibars (hPa) * 16, this is the "Kollsman" window setting on the altimeter)
        Offset<short> ofonGround                = new Offset<short>("~monitor", 0x0366); // READ ONLY               - Plane on ground (0=Airborne, 1=On Ground (NB not changed in Slew mode))
        Offset<byte> ofstallWarning             = new Offset<byte>("~monitor", 0x036C);  // READ ONLY               - Stall Warning (0=Inactive, 1=Stalling)
        Offset<byte> ofoverspeed                = new Offset<byte>("~monitor", 0x036D);  // READ ONLY               - Overspeed Warning (0=Inactive, 1=Overspeeding)
        //Offset<ushort> ofreliability            = new Offset<ushort>("~monitor", 0x0372); // RW                     - Reliabillity % (0-100%)
        Offset<long> ofcurrentLatitude          = new Offset<long>("~monitor", 0x0560);  // RW                      - Latitude of aircraft (#*90/(10001750*65536*65536)) (-ve for South, +ve for North. See expression for conversion. Can be written to move aircraft: in FS2002 only in slew or pause states)
        Offset<long> ofcurrentLongitude         = new Offset<long>("~monitor", 0x0568); // RW                       - Longitude of aircraft (#*360/(65536*65536*65536*65536))) (-ve for West, +ve for East. See expression for conversion. Can be written to move aircraft: in FS2002 only in slew or pause states)
        Offset<long> ofcurrentAltitude          = new Offset<long>("~monitor", 0x0570); // RW                       - Altitude of aircraft (#*3.28084/(65536*65536)) (AGL. Can be written to move aircraft: in FS2002 only in slew or pause states)
        Offset<int> ofcurrentPitch              = new Offset<int>("~monitor", 0x0578);  // RW                       - Pitch (#*360/(65536*65536)) (0=level, -ve=pictch up, +ve=pitch down, degrees. (Only settable in Slew mode except in FS2004))
        Offset<int> ofcurrentBank               = new Offset<int>("~monitor", 0x057C); // RW                        - Bank (#*360/(65536*65536)) (-ve right bank, +ve left bank. Only settable in slew mode except in FS2004)
        Offset<uint> ofcurrentHDG               = new Offset<uint>("~monitor", 0x0580);  // RW                      - Heading (#*360/(65536*65536)) (Slew-mode needs to be active to set heading except in FS2004)
        Offset<ushort> ofslew                   = new Offset<ushort>("~monitor", 0x05DC); // RW                     - Slew Mode (0=not slew mode, 1=slew mode)
        Offset<byte> ofengineType               = new Offset<byte>("~monitor", 0x0609); // READ ONLY                - Engine type (0=Piston (and some Helos using the pistom model), 1=Jet, 2=Sailplane, 3=Helo, 4=Rocket, 5=Turboprop)
        Offset<uint> ofapAvail                  = new Offset<uint>("~monitor", 0x0764); //                          - Autopilot available (0=no autopilot, 1=A/P available)
        Offset<uint> ofMonitorAP                = new Offset<uint>("~monitor", 0x07BC); //                          - AP Master Switch (0=Off, 1=Active)
        Offset<uint> ofMonitorAT                = new Offset<uint>("~monitor", 0x07DC); //                          - AT Speed Hold Switch (0=Off, 1=Active)
        Offset<uint> ofMonitorATM               = new Offset<uint>("~monitor", 0x07E4); //                          - AT Mach Hold Switch (0=Off, 1=Active)
        
        //Offset<ushort> ofcrashDetection         = new Offset<ushort>("~monitor", 0x0830); // RW                     - Crash detection (0=Ignore Crash, 1=Detect Crash and restart, 2=Detect Crash and show Graph (last is not applicable to FS2002/4))
        //Offset<byte> ofcrashDetectionFSX        = new Offset<byte>("~monitor", 0x0832); // READ ONLY                - FSX Crash detection (0=Ignore Crash, 1=Detect Crash)
        Offset<short> ofcrashed                 = new Offset<short>("~monitor", 0x0840); // READ ONLY               - Crashed (0=Everything ok, 1=Crashed)
        Offset<short> ofengineCount             = new Offset<short>("~monitor", 0x0AEC);  // READ ONLY              - Number of engines 
        Offset<short> ofsimulationRate          = new Offset<short>("~monitor", 0x0C1A); // RW                      - Simulation rate (#/256) (256 = 1X. You can stop simulation by setting 0 here)
        //Offset<ushort> ofrealism                = new Offset<ushort>("~monitor", 0x0C44); // RW                     - Realism 0-100% (0-100)
        Offset<short> ofvisibility              = new Offset<short>("~monitor", 0x0E8A); // Statute Miles           - Current visibillity (#/100) (Statute miles * 100)
        Offset<short> ofoat                     = new Offset<short>("~monitor", 0x0E8C); // Centigrade              - OAT (#/256) (C * 256)
        Offset<short> ofdewPoint                = new Offset<short>("~monitor", 0x0E8E); // Centigrade              - Dew point (#/256) (C * 256)

        //Offset<ushort> ofwindSpeed              = new Offset<ushort>("~monitor", 0x0E90); // knots                  - Ambient wind speed (knots)
        //Offset<ushort> ofwindDirection          = new Offset<ushort>("~monitor", 0x0E92); //                        - Ambient wind direction (#*360/65536) (65536 = 360, N.B. Degrees MAG for surface layer, TRUE for others (see 0EEE for altitude))


        Offset<ushort> ofcloudBase              = new Offset<ushort>("~monitor", 0x0EA4); // Metres                 - Lower cloud base (#*3.28084) (metres AMSL)
        Offset<ushort> ofcloudCover             = new Offset<ushort>("~monitor", 0x0EA6); // Oktas of 65535         - Lower cloud cover ((#+1)/8192) (65535=overcast, then steps to 0 clear)
        Offset<ushort> ofpressure               = new Offset<ushort>("~monitor", 0x0EC6); // millibars              - Pressure (QNH) (#/16) (mb * 16)
        Offset<ushort> ofsurfaceTurbuluence     = new Offset<ushort>("~monitor", 0x0F76);  // 0 - 255 scale         - Surface wind turbulence (0-255?)
        Offset<ushort> ofsurfaceGusts           = new Offset<ushort>("~monitor", 0x0F78);  // knots                 - Surface wind gusts (NZ=gusts enabled)

        Offset<double> ofe1ff                   = new Offset<double>("~monitor", 0x0918); //                        - Engine 1 Fuel Flow (PPH)
        Offset<double> ofe2ff                   = new Offset<double>("~monitor", 0x09B0); //                        - Engine 2 Fuel Flow (PPH)
        Offset<double> ofe3ff                   = new Offset<double>("~monitor", 0x0A48); //                        - Engine 3 Fuel Flow (PPH)
        Offset<double> ofe4ff                   = new Offset<double>("~monitor", 0x0AE0); //                        - Engine 4 Fuel Flow (PPH)

        Offset<short> ofGForce                  = new Offset<short>("~monitor", 0x11BA); //                         - G Force (#/625)
        Offset<byte> oftod                      = new Offset<byte>("~monitor", 0x115E); // READ ONLY                - Time of Day Indicator (1=Day, 2=Dusk/Dawn, 4=Night)
        Offset<uint> ofcurrentMach              = new Offset<uint>("~monitor", 0x11C6); // READ ONLY                - Mach speed (#/20480)

        Offset<double> ofwindZcomponent         = new Offset<double>("~monitor", 0x2DD8); //                        - Ambient wind Z component in relation to aircraft (+ve headwind, -ve tailwind) FPS

        Offset<byte> ofairportNameDisplay       = new Offset<byte>("~monitor", 0x305D); // READ ONLY                - 
        Offset<ushort> ofairFileChange          = new Offset<ushort>("~monitor", 0x32FC); // RW                     - AIR file change counter (Incremented by 1 when AIR file pathname at 3C00 changes)
        Offset<byte> ofready                    = new Offset<byte>("~monitor", 0x3364); // READ ONLY                - FS2004 ready to fly flag (FS2004, zero = ready to fly (always zero before FS2004))
        //Offset<byte> ofpausedInMenu             = new Offset<byte>("~monitor", 0x3365); // READ ONLY                - Paused in menu flag (NZ means FS is in a menu or frozen whilst a resulting amodal dialogue is used)

        Offset<double> ofwindSpeed              = new Offset<double>("~monitor", 0x3488); //                        - Ambient wind speed (metres per second)
        Offset<double> ofwindDirection          = new Offset<double>("~monitor", 0x3490); //                        - Ambient wind direction (degrees True)

        Offset<double> ofcurrentPressureAlt     = new Offset<double>("~monitor", 0x34B0); // READ ONLY              - Pressure altitude (metres) (This is the indicated altitude when the altimeter Kollsman setting is 1013.2 hPa (29.92").)

        Offset<uint> ofEng1Boost                = new Offset<uint>("~monitor", 0x383C); //                          - Engine 1 Emergency Boost
        Offset<double> ofEng1BoostDur           = new Offset<double>("~monitor", 0x3840); //                        - Engine 1 Emergency Boost Duration

        Offset<string> ofairFile                = new Offset<string>("~monitor", 0x3C00, 256); //READ ONLY          - Current AIR file (String up to 256 bytes, zero terminated, giving pathname of current AIR file, from "Aircraft\" .... to ..." .AIR". Priovided by FSUIPC.)
        Offset<string> ofaircraftName           = new Offset<string>("~monitor", 0x3D00, 256); // READ ONLY         - Aircraft name string (String of up to 256 characters giving the current aircraft name (in FS2k only).)

        Offset<uint> ofSetAP                    = new Offset<uint>("~ap", 0x07BC); //                               - AP Master Switch (0=Off, 1=Active)
        Offset<uint> ofSetAT                    = new Offset<uint>("~ap", 0x07DC); //                               - AT Speed Hold Switch (0=Off, 1=Active)
        Offset<uint> ofSetATM                   = new Offset<uint>("~ap", 0x07E4); //                               - AP Mach Hold Switch (0=Off, 1=Active)

        Offset<byte> ofSimSpecificVersion       = new Offset<byte>("~initial", 0x3124); //                          - 
        Offset<ushort> ofSimVersion             = new Offset<ushort>("~initial", 0x3308); //                        - FS version (1=FS98, 2=FS2K, 3=CFS2, 4=CFS1, 5=reserved, 6=FS2002, 7=FS2004, 8=FSX, 9=ESP, 10=P3D)
        Offset<string> ofFSLocation             = new Offset<string>("~initial", 0x3E00, 256); //                   - Folder path to Flight Sim (Provides full path details to the main FS folder, in UNC ("Iniversal Naming convention") format when the PC is on a Windows Network, so remote applications can still find it.  (UNC form is \\pcname\ ....). The path ends in a '\' character and zero terminator. (Max total length is 256))

        //Offset<byte> ofSetSecond                = new Offset<byte>("~settime", 0x023A, true);
        //Offset<byte> ofSetZuluHour              = new Offset<byte>("~settime", 0x023B, true); 
        //Offset<byte> ofSetZuluMinute            = new Offset<byte>("~settime", 0x023C, true); 
        //Offset<ushort> ofSetdayOfYear           = new Offset<ushort>("~settime", 0x023E, true);
        //Offset<ushort> ofSetzuluYear            = new Offset<ushort>("~settime", 0x0240, true);

        Offset<string> ofDisplayMessage         = new Offset<string>("~displaytext", 0x3380, 128, true); //         - Text display in FS (128 byte area, containing messages intercepted by AdvDisplay (if running). Also, can write messages for display here, then set delay/scroll option in 32FA.)
        Offset<short> ofDisplayDuration         = new Offset<short>("~displaytext", 0x32FA, true); //               - Writes to here makes FSUIPC display the last string written to 3380. The value written here is the Delay time, in seconds, till the message is cleared(0=leave till replaced), or -1 for scrolling(if that option is set in FS).

        #endregion

        private bool errorOccured;
        private int syncObject;
        private string fsuipcVersionString;
        private string aircraftName;
        private bool lostConnectionThrown;
        private FSData lastDataSent;

        private FlightSimFactory factory = new FlightSimFactory();
        private DateTime errorStarted;
        private List<FlightSimulatorException> exceptionList;
        private PayloadServices payload;
        private Statistics stats;
        private readonly System.Timers.Timer timer;
        private Version fsuipcVersion;
        private IFlightSim fsVersion;
        private IAircraftConfig aircraftConfig;
        private ILogger logger = NullLogger.Instance;
        private IFSExport export = NullExport.Instance; 

        private LimitedStack<long> timerIntervals;

        /// <summary>
        /// When Simulator data has been retrieved, this event is called.
        /// </summary>
        public event EventHandler<SimEventArgs> SimulatorDataReceived;

        /// <summary>
        /// When a simulator error has been retreived, this event is called.
        /// </summary>
        public event EventHandler<SimErrorArgs> SimulatorError;
        
        /// <summary>
        /// Get or Set Config INI Location, used for custom locations.
        /// </summary>
        public string CustomINILocation { get; set; }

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
            timerIntervals = new LimitedStack<long>(1000);
        }

        /// <summary>
        /// Attaches a logger to the connector to output logging
        /// </summary>
        /// <param name="logger">logger interface</param>
        public void AttachLogger(ILogger logger)
        {
            this.logger = logger;
        }

        /// <summary>
        /// Attaches an export to the FSUIPC Connector to output csv file
        /// </summary>
        /// <param name="export">export interface</param>
        public void AttachExporter(IFSExport export)
        {
            this.export = export;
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
            lostConnectionThrown = false;

            try
            {
                FSUIPCConnection.Open();
                FSUIPCConnection.Process("~initial");

                fsVersion = factory.GetFlightSim(ofSimVersion.Value, ofSimSpecificVersion.Value, ofFSLocation.Value);

                if (!string.IsNullOrEmpty(CustomINILocation))
                    fsVersion.SimulatorConfig.UpdateConfigLocation(CustomINILocation);

                payload = FSUIPCConnection.PayloadServices;
                stats = FSUIPCConnection.Statistics;

                fsuipcVersion = new Version(FSUIPCConnection.FSUIPCVersion.Major, FSUIPCConnection.FSUIPCVersion.Minor, FSUIPCConnection.FSUIPCVersion.Build);
                fsuipcVersionString = FSUIPCConnection.FSUIPCVersion.ToString();

                logger.Log("FSUIPC : " + fsuipcVersionString, true);
                logger.Log("Flight Sim : " + fsVersion.Name, true);
                logger.Log("Flight Sim Location : " + fsVersion.FlightSimulatorPath, true);

                if (FSUIPCConnection.IsConnectedToWideClient)
                {
                    FSUIPCConnection.Close();
                    throw new FlightSimulatorException("WideClient Connection has been refused");
                }

                if (fsVersion.SimulatorConfig.IsError)
                {
                    FSUIPCConnection.Close();
                    throw new FlightSimulatorException($"Unable to read FS INI File. Error : " + fsVersion.SimulatorConfig.ErrorMessage);
                }

                if (!fsVersion.CheckFSUIPCVersion(fsuipcVersion))
                {
                    FSUIPCConnection.Close();
                    throw new FlightSimulatorException($"Incompatible FSUIPC Version. Version Found = {fsuipcVersionString}, Version Needed = {fsVersion.FSUIPCVersionNeeded}");
                }

                if (fsVersion == UnknownFlightSimulator.Instance)
                {
                    FSUIPCConnection.Close();
                    throw new FlightSimulatorException($"Unknown Flight Simulator. Offset 3308 = {ofSimVersion.Value}, Offset 3124 = {ofSimSpecificVersion.Value}");
                }

                timer.Start();
            }
            catch (FSUIPCException ex)
            {
                throw new FlightSimulatorException("Error Connecting to Flight Simulator", ex, FlightSimulatorError.CONNECTION_ERROR);
            }
        }

        /// <summary>
        /// Closes connection to flight simulator.  Stops polling data.
        /// </summary>
        public void Close()
        {
            timer.Stop();

            var counter = 0;
            while(Interlocked.CompareExchange(ref syncObject, -1, 0) != 0)
            {
                Task.Delay(1);
                counter++;
                if (counter >= 5000)
                    break;
            }

            if (FSUIPCConnection.IsOpen)
                FSUIPCConnection.Close();

            logger.Log("Stopping Timer, Closing Connection");

            try
            {
                export.SaveLog();
            }
            catch (Exception ex)
            {
                logger.LogError(ex);
            }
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
            FSUIPCConnection.DeleteGroup("~settime");
            FSUIPCConnection.DeleteGroup("~displaytext");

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
            ofSetAT.Value = value ? (uint)1 : 0;
            ofSetATM.Value = value ? (uint)1 : 0;

            try
            {
                FSUIPCConnection.Process("~ap");
            }
            catch (FSUIPCException ex)
            {
                var fsEX = new FlightSimulatorException("Error occured setting Autopilot Value", ex, FlightSimulatorError.SET_AUTOPILOT_ERROR);
                exceptionList.Add(fsEX);
                throw fsEX;
            }
        }

        /// <summary>
        /// Will Set the Simulator Date Time
        /// </summary>
        /// <param name="value">The DateTime Parameter you wish to set simulator to</param>
        /// <exception cref="FlightSimulatorException">An error occured setting value</exception>
        public void SetDateTime(DateTime value)
        {
            //ofSetZuluHour.Value = (byte)value.Hour;
            //ofSetZuluMinute.Value = (byte)value.Minute;
            //ofSetSecond.Value = (byte)value.Second;
            //ofSetzuluYear.Value = (ushort)value.Year;
            //ofSetdayOfYear.Value = (ushort)value.DayOfYear;
            while (Interlocked.CompareExchange(ref syncObject, 2, 0) != 2)
            {
                Task.Delay(10);
            }

            try
            {
                //FSUIPCConnection.Process("~settime");
                FSUIPCConnection.UTCDateTime = value;
            }
            catch (FSUIPCException ex)
            {
                var fsEX = new FlightSimulatorException("Error occured setting DateTime Value", ex, FlightSimulatorError.SET_TIMEDATE_ERROR);
                exceptionList.Add(fsEX);
                throw fsEX;
            }
            finally
            {
                syncObject = 0;
            }

        }

        /// <summary>
        /// Will Display a message within flight simulaot
        /// </summary>
        /// <param name="message">The message to display</param>
        /// <param name="duration">The duration in seconds to show the message</param>
        public void DisplayMessage(string message, short duration)
        {
            ofDisplayDuration.Value = duration;
            ofDisplayMessage.Value = message;

            try
            {
                FSUIPCConnection.Process("~displaytext");
            }
            catch (FSUIPCException ex)
            {
                var fsEX = new FlightSimulatorException("Error occured setting display text", ex, FlightSimulatorError.DISPLAY_TEXT_ERROR);
                exceptionList.Add(fsEX);
                throw fsEX;
            }
        }

        /// <summary>
        /// Will top up fuel tanks to 100%
        /// </summary>
        public void FillFuel()
        {
            while (Interlocked.CompareExchange(ref syncObject, 2, 0) != 2)
            {
                Task.Delay(10);
            }

            try
            {
                payload.RefreshData();
                
                foreach (var tank in payload.FuelTanks)
                {
                    if (tank.IsPresent)
                        tank.LevelPercentage = 100;
                }

                payload.WriteChanges();
            }
            catch (FSUIPCException ex)
            {
                var fsEX = new FlightSimulatorException("Error occured setting fuel level", ex, FlightSimulatorError.SETTING_FUEL_ERROR);
                exceptionList.Add(fsEX);
                throw fsEX;
            }
            finally
            {
                syncObject = 0;
            }
        }

        private void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            var sw = new Stopwatch();

            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");

            // Make sure this routine is only ever entered by one thread.  If this routine hasn't completed when it runs again it will be skipped
            // by subsequent threads until this one has completed.
            int sync = Interlocked.CompareExchange(ref syncObject, 1, 0);
            if (sync == 0)
            {
                sw.Start();
                try
                {
                    // Gets simulator data and will fire the event that the data has been received.
                    var simData = GetSimulatorData();
                    SimulatorDataReceived?.Invoke(this, new SimEventArgs(simData));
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
                            if (!FSUIPCConnection.IsOpen)
                                FSUIPCConnection.Open();
                        }
                        catch (Exception) // Discard any exception that occurs during attempted opening of connection.
                        { }

                        if (errorStarted <= DateTime.UtcNow.AddSeconds(-30) && !lostConnectionThrown)
                        {
                            // 30 seconds has expired since the error started and still occuring, time to give up the ghost
                            // close connection, invoke final error event and stop timer.  This will STOP all data collection until another 
                            // open command is called.
                            syncObject = 0;
                            Close();
                            var newEX = new FlightSimulatorException("Connection Lost", FlightSimulatorError.CONNECTION_LOST);
                            SimulatorError?.Invoke(this, new SimErrorArgs(newEX));
                            lostConnectionThrown = true;
                        }
                        else
                        {
                            SimulatorDataReceived?.Invoke(this, new SimEventArgs(lastDataSent));
                        }
                    }
                }
                catch (Exception ex)
                {
                    timer.Stop();
                    ThreadPool.QueueUserWorkItem(a => throw new Exception("Exception in FS Timer", ex));
                }
                sw.Stop();
                timerIntervals.Push(sw.ElapsedMilliseconds);

                UpdateTimerInterval();

                syncObject = 0;
            }
        }

        private void UpdateTimerInterval()
        {
            if (timerIntervals.Count > 500)
            {
                var avg = Math.Round(timerIntervals.Average(), 0);
                if (avg >= 30 && avg <= 150 && Math.Abs(avg - timer.Interval) >= 5)
                {
                    logger.Log($"Polling interval changed to {avg} ms", true);
                    timer.Interval = avg;
                }
            }
        }

        private FSData GetSimulatorData()
        {
            var sw = new Stopwatch();
            sw.Start();

            DateTime dtZulu, dtLocal;

            try
            {
                FSUIPCConnection.Process("~monitor");
                payload.RefreshData();
                dtZulu = FSUIPCConnection.UTCDateTime; //fsVersion.GetDateTime(ofzuluYear.Value, ofzuluMonth.Value, ofzuluDay.Value, ofZuluHour.Value, ofZuluMinute.Value, ofSecond.Value, ofdayOfYear.Value);
                dtLocal = FSUIPCConnection.LocalDateTime; //dtZulu.AddMinutes(-oftimeOffset.Value);
            }
            catch (Exception ex)
            {
                throw new FlightSimulatorException("An Error occured processing the data", ex, FlightSimulatorError.PROCESSING_ERROR);
            }

            // get aircraft config data
            if (aircraftName != ofaircraftName.Value)
            {
                aircraftName = ofaircraftName.Value;
                aircraftConfig = new AircraftConfig(fsVersion.FlightSimulatorPath, ofairFile.Value);
                logger.Log("Aircraft : " + aircraftName, true);
                logger.Log("Engine : " + ofengineCount.Value.ToString() + " - " + ((EngineType)ofengineType.Value).ToString(), true);
            }

            var tod = GetTimeOfDay(fsVersion, oftod.Value, dtLocal);

            var simData = SimulatorDataBuilder
                .Initialize()
                .AddSimulatorVersion(fsVersion)
                .AddFSUIPCVersion(fsuipcVersion, fsuipcVersionString, FSUIPCConnection.DLLVersion, FSUIPCConnection.IsConnectedToWideClient)
                .AddTimeData(dtZulu, dtLocal, tod, (Season)ofseason.Value)
                .AddSimulatorData(ofpaused.Value.IsTrue(), ofslew.Value.IsTrue(), !ofready.Value.IsTrue(), ofcrashed.Value.IsTrue(), Convert.ToInt16(ofsimulationRate.Value / 256), ofairportNameDisplay.Value)
                .Build();

            var aircraftData = AircraftDataBuilder
                .Initialize()
                .AddConfig(aircraftConfig)
                .AddAircraft(ofaircraftName.Value, ofairFile.Value, ofairFileChange.Value, ofonGround.Value.IsTrue(), ofstallWarning.Value.IsTrue(), ofoverspeed.Value.IsTrue())
                .AddPosition(new Latitude(ofcurrentLatitude.Value), new Longitude(ofcurrentLongitude.Value), Altitude.FromMetres(ofcurrentGA.Value / 256D), Altitude.FromMetres(ofcurrentAltitude.Value / (65536D * 65536D)), Altitude.FromMetres(ofcurrentPressureAlt.Value))
                .AddSpeeds(Velocity.FromMetresPS(ofcurrentGS.Value / 65536D), ofcurrentTAS.Value / 128D, ofcurrentIAS.Value / 128D, ofcurrentBPA.Value / 128D, Velocity.FromMetresPS(ofcurrentVS.Value / 256D), Velocity.FromMach(ofcurrentMach.Value / 20480D))
                .AddOrientation(ofcurrentHDG.Value * 360D / (65536D * 65536D), ofcurrentMagVar.Value * 360D / 65536D, -(ofcurrentPitch.Value * 360D / (65536D * 65536D)), ofcurrentBank.Value * 360D / (65536D * 65536D), ofGForce.Value / 625D)
                .AddEngines(ofengineCount.Value, (EngineType)ofengineType.Value, Convert.ToBoolean(ofEng1Boost.Value), ofEng1BoostDur.Value)
                .AddWeights(Mass.FromKilograms(payload.FuelWeightKgs), Mass.FromKilograms(payload.GrossWeightKgs), Mass.FromPounds(ofe1ff.Value + ofe2ff.Value + ofe3ff.Value + ofe4ff.Value))
                .AddAutopilot(ofapAvail.Value.IsTrue(), ofMonitorAP.Value.IsTrue(), ofMonitorAT.Value.IsTrue() || ofMonitorATM.Value.IsTrue())
                .Build();

            var weatherData = WeatherDataBuilder
                .Initialize()
                .AddWinds(Velocity.FromMetresPS(ofwindSpeed.Value), ofwindDirection.Value, ofsurfaceTurbuluence.Value / 255D, ofsurfaceGusts.Value, Velocity.FromFPS(ofwindZcomponent.Value))
                .AddClouds(Convert.ToUInt16(ofcloudCover.Value / 8192D), GetCloudOktaFromInt(Convert.ToUInt16(ofcloudCover.Value / 8192D)), Altitude.FromMetres(ofcloudBase.Value), Distance.FromStatuteMiles(ofvisibility.Value / 100D), Altitude.FromMetres(ofcurrentGA.Value / 256D))
                .AddTemperature(ofoat.Value / 256D, ofdewPoint.Value / 256D)
                .AddPressure(Pressure.FromHectopascals(ofpressure.Value / 16D))
                .Build();

            var data = new FSData()
            {
                Aircraft = aircraftData,
                Simulator = simData,
                Weather = weatherData,
                WatchDog = sw.ElapsedMilliseconds,
                DataDateTime = DateTime.UtcNow,
                SimConnector = this
            };

            lastDataSent = data;

            export.LogData(data);

            sw.Stop();

            logger.LogIf(sw.ElapsedMilliseconds > 1000, $"FSUIPC Data Gathering took {sw.ElapsedMilliseconds} ms");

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

        private TimeofDay GetTimeOfDay(IFlightSim fSVersion, byte tod, DateTime dtLocal)
        {
            switch (tod)
            {
                case 0: return TimeofDay.DAWN;
                case 1: return TimeofDay.DAY;
                case 2:
                    if (fSVersion is FlightSimulator9 && dtLocal.Hour <= 12) return TimeofDay.DAWN;
                    return TimeofDay.DUSK;
                case 3: case 4: default: return TimeofDay.NIGHT;
            }

        }
 
    }
}
