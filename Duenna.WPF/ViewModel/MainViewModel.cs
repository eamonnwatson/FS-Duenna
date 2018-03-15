using Duenna.WPF.Interfaces;
using Duenna.WPF.Services;
using EW.Duenna.Interfaces;
using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.CommandWpf;
using System.Reflection;
using System;
using EW.Duenna;
using EW.Duenna.Enums;
using EW.FlightSimulator.Common.Connector;
using System.Collections.Generic;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Units;
using System.Diagnostics;
using System.Threading.Tasks;
using EW.FlightSimulator.Common.Interfaces;
using EW.FlightSimulator.Common;
using System.Drawing;
using System.IO;
using System.Drawing.Imaging;
using GalaSoft.MvvmLight.Messaging;
using GalaSoft.MvvmLight.Threading;
using System.Threading;
using Microsoft.Practices.ServiceLocation;
using System.Linq;

namespace Duenna.WPF.ViewModel
{
    /// <summary>
    /// This class contains properties that the main View can data bind to.
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private const string DIALOG_CAPTION = "FS Duenna";
        private const string CLOSE_DIALOG_TEXT = "Closing Application\r\n\r\nAre you sure you wish to terminate the application?";
        private const string CONNECT_ERROR_TEXT = "There was an error connecting to Flight Simulator. Please be sure you are using one of the following:\r\n" +
            "  Microsoft Flight Simulator 2004\r\n  Microsoft Flight Simulator X\r\n  Microosft Flight Simulator X : Steam Edition\r\n  Lockheed Martin Prepar3D v2\r\n  Lockheed Martin Prepar3D v3\r\n  Lockheed Martin Prepar3D v4\r\n\r\n" +
            "Also please be sure you are using the correct version of FSUIPC (available at http://www.schiratti.com/dowson.html)\r\n  Version 3.999z is required for FS2004\r\n  Version 4.950 is minimum required for FSX/FSX-SE/P3D V2/V3\r\n" + 
            "  Version 5.1 is minimum required for P3D V4\r\n\r\n" +
            "Error Message : {0}";

        private readonly IMonitor monitor;
        private readonly IDialogService dialog;
        private readonly IWindowManager windowmanager;
        private Airport departureAirport;
        private DateTime lastPointUTC;
        private MonitorData monitorData;
        private List<string> flightErrors = new List<string>();
        private ILogger logger = NullLogger.Instance;

        private string fileLocation = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "FS-Duenna");

        private string version;
        public string DisplayVersion
        {
            get { return version; }
            set { Set(ref version, value); }
        }

        private bool displayConnect = true;
        public bool DisplayConnect
        {
            get { return displayConnect; }
            set { Set(ref displayConnect, value); }
        }

        private bool displayTake = true;
        public bool DisplayTake
        {
            get { return displayTake; }
            set { Set(ref displayTake, value); }
        }

        private bool displayReset = true;
        public bool DisplayReset
        {
            get { return displayReset; }
            set { Set(ref displayReset, value); }
        }

        private bool displayDrop = true;
        public bool DisplayDrop
        {
            get { return displayDrop; }
            set { Set(ref displayDrop, value); }
        }

        private string trackerLocation;
        public string TrackerLocation
        {
            get { return trackerLocation; }
            set { Set(ref trackerLocation, value); }
        }

        private string trackerAirportLocation;
        public string TrackerAirportLocation
        {
            get { return trackerAirportLocation; }
            set { Set(ref trackerAirportLocation, value); }
        }

        private string trackerAircraft;
        public string TrackerAircraft
        {
            get { return trackerAircraft; }
            set { Set(ref trackerAircraft, value); }
        }

        private string trackerMaxValues;
        public string TrackerMaxValues
        {
            get { return trackerMaxValues; }
            set { Set(ref trackerMaxValues, value); }
        }

        private string trackerOverspeed;
        public string TrackerOverspeed
        {
            get { return trackerOverspeed; }
            set { Set(ref trackerOverspeed, value); }
        }

        private string trackerInverted;
        public string TrackerInverted
        {
            get { return trackerInverted; }
            set { Set(ref trackerInverted, value); }
        }

        private string trackerTimeDateUTC;
        public string TrackerTimeDateUTC
        {
            get { return trackerTimeDateUTC; }
            set { Set(ref trackerTimeDateUTC, value); }
        }

        private string trackerBaton;
        public string TrackerBaton
        {
            get { return trackerBaton; }
            set { Set(ref trackerBaton, value); }
        }

        private string trackerBatonError;
        public string TrackerBatonError
        {
            get { return trackerBatonError; }
            set { Set(ref trackerBatonError, value); }
        }

        private string trackerBatonLine2;
        public string TrackerBatonLine2
        {
            get { return trackerBatonLine2; }
            set { Set(ref trackerBatonLine2, value); }
        }

        private bool trackerError;
        public bool TrackerError
        {
            get { return trackerError; }
            set { Set(ref trackerError, value); }
        }

        private string autoBatonText;
        public string AutoBatonText
        {
            get { return autoBatonText; }
            set { Set(ref autoBatonText, value); }
        }

        private string batonWingmanText;
        public string BatonWingmanText
        {
            get { return batonWingmanText; }
            set { Set(ref batonWingmanText, value); }
        }

        private string autopilotText;
        public string AutopilotText
        {
            get { return autopilotText; }
            set { Set(ref autopilotText, value); }
        }

        private bool autoBatonChecked;
        public bool AutoBatonChecked
        {
            get { return autoBatonChecked; }
            set { AutoBatonText = value ? "ENABLED" : "DISABLED"; Set(ref autoBatonChecked, value); }
        }

        private bool autopilotChecked;
        public bool AutopilotChecked
        {
            get { return autopilotChecked; }
            set { AutopilotText = value ? "ENABLED" : "DISABLED"; Set(ref autopilotChecked, value); }
        }

        private string flightsim;
        public string Flightsim
        {
            get { return flightsim; }
            set { Set(ref flightsim, value); }
        }

        private string connectionStatus;
        public string ConnectionStatus
        {
            get { return connectionStatus; }
            set { Set(ref connectionStatus, value); }
        }

        private string duennaStatus = "NOT CONNECTED";
        public string DuennaStatus
        {
            get { return duennaStatus; }
            set { Set(ref duennaStatus, value); }
        }

        private string duennaSubStatus = "";
        public string DuennaSubStatus
        {
            get { return duennaSubStatus; }
            set { Set(ref duennaSubStatus, value); SubStatusVisible = !string.IsNullOrWhiteSpace(value); }
        }

        private bool subStatusVisible = false;
        public bool SubStatusVisible
        {
            get { return subStatusVisible; }
            set { Set(ref subStatusVisible, value); }
        }

        private FlightStatus flightStatus;
        public FlightStatus FlightStatus
        {
            get { return flightStatus; }
            set { Set(ref flightStatus, value); }
        }

        private bool allowButtons;
        public bool AllowButtons
        {
            get { return allowButtons; }
            set { Set(ref allowButtons, value); }
        }

        private bool showError;
        public bool ShowError
        {
            get { return showError; }
            set { Set(ref showError, value); }
        }

        private string errorMsg;
        public string ErrorMsg
        {
            get { return errorMsg; }
            set { Set(ref errorMsg, value); }
        }

        private bool enableAutoBaton;
        public bool EnableAutoBaton
        {
            get { return enableAutoBaton; }
            set { Set(ref enableAutoBaton, value); }
        }

        private bool enableBatonWingman;
        public bool EnableBatonWingman
        {
            get { return enableBatonWingman; }
            set { Set(ref enableBatonWingman, value); }
        }

        private bool enableAutopilot;
        public bool EnableAutopilot
        {
            get { return enableAutopilot; }
            set { Set(ref enableAutopilot, value); }
        }

        private string duennaStatusMessage;
        public string DuennaStatusMessage
        {
            get { return duennaStatusMessage; }
            set { Set(ref duennaStatusMessage, value); }
        }

        public RelayCommand<ICloseable> CloseCommand { get; private set; }
        public RelayCommand ConnectCommand { get; private set; }
        public RelayCommand<bool> AutoBatonCommand { get; private set; }
        public RelayCommand<bool> AutopilotCommand { get; private set; }
        public RelayCommand TopUpFuelCommand { get; private set; }
        public RelayCommand SyncDateTimeCommand { get; private set; }
        public RelayCommand AboutCommand { get; private set; }
        public RelayCommand TakeCommand { get; private set; }
        public RelayCommand DropCommand { get; private set; }
        public RelayCommand ResetCommand { get; private set; }

        /// <summary>
        /// Initializes a new instance of the MainViewModel class.
        /// </summary>
        public MainViewModel(IMonitor inMonitor, IDialogService ds, IWindowManager wm)
        {
            monitor = inMonitor;
            dialog = ds;
            windowmanager = wm;

            if (IsInDesignMode)
            {
                DesignSetup();
            }
            else
            {
                VMSetup();
            }
        }

        public override void Cleanup()
        {
            // Clean up if needed
            logger.Log("Shutting Down", true);
            monitor.Stop();
            base.Cleanup();
        }

        private void DesignSetup()
        {
            DisplayVersion = "FS Duenna Design";
            TrackerAircraft = "NO ACTIVE FLIGHT";
            TrackerAirportLocation = "NO ACTIVE FLIGHT";
            TrackerBaton = "NO ACTIVE FLIGHT";
            TrackerInverted = "NO ACTIVE FLIGHT";
            TrackerLocation = "NO ACTIVE FLIGHT";
            TrackerMaxValues = "NO ACTIVE FLIGHT";
            TrackerOverspeed = "NO ACTIVE FLIGHT";
            TrackerTimeDateUTC = "NO ACTIVE FLIGHT";
            TrackerBatonError = "NO ERRORS";
            TrackerBatonLine2 = "TEST ERROR";
            ConnectionStatus = "NOT CONNECTED";
            BatonWingmanText = "NONE";
            Flightsim = "NONE";
            AutoBatonChecked = false;
            AutopilotChecked = false;
            AllowButtons = true;
            FlightStatus = FlightStatus.INVALID;
        }

        private void VMSetup()
        {
            logger = ServiceLocator.Current.GetInstance<ILogger>();

            monitor.AttachLogger(logger);
            monitor.DataReceived += Monitor_DataReceived;
            monitor.ValidationReceived += Monitor_ValidationReceived;
            monitor.AutoBatonDisarmed += Monitor_AutoBatonDisarmed;

            var ver = Assembly.GetExecutingAssembly().GetName(false).Version;
            DisplayVersion = $"FS Duenna V{ver.Major}";
#if BETA
            DisplayVersion += " BETA";
#endif
            CloseCommand = new RelayCommand<ICloseable>(CloseWindow);
            ConnectCommand = new RelayCommand(ConnectToFS);
            AutoBatonCommand = new RelayCommand<bool>(AutoBatonSet);
            AutopilotCommand = new RelayCommand<bool>(AutopilotSet);

            TopUpFuelCommand = new RelayCommand(
                () => 
                {
                    try
                    {
                        monitor.TopUpFuel();
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex);
                        dialog.ShowError("There was an error topping up the fuel.\r\n\r\nError : " + ex.Message, "FS-Duenna");
                    }
                });

            SyncDateTimeCommand = new RelayCommand(
                () =>
                {
                    try
                    {
                        monitor.SyncDateTime();
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex);
                        dialog.ShowError("There was an error synching the date/time.\r\n\r\nError : " + ex.Message, "FS-Duenna");
                    }
                });

            AboutCommand = new RelayCommand(() => windowmanager.ShowModalDialog("About"));
            TakeCommand = new RelayCommand(TakeBaton);
            DropCommand = new RelayCommand(DropBaton);
            ResetCommand = new RelayCommand(ResetBaton);

            SetInitialValues();

            DisplayConnect = true;

        }

        private void SetInitialValues()
        {
            TrackerAircraft = "NO ACTIVE FLIGHT";
            TrackerAirportLocation = "NO ACTIVE FLIGHT";
            TrackerBaton = "NO ACTIVE FLIGHT";
            TrackerInverted = "NO ACTIVE FLIGHT";
            TrackerLocation = "NO ACTIVE FLIGHT";
            TrackerMaxValues = "NO ACTIVE FLIGHT";
            TrackerOverspeed = "NO ACTIVE FLIGHT";
            TrackerTimeDateUTC = "NO ACTIVE FLIGHT";
            TrackerBatonError = "NO ERRORS";
            TrackerBatonLine2 = string.Empty;
            TrackerError = false;
            FlightStatus = FlightStatus.INVALID;
            ConnectionStatus = "NOT CONNECTED";
            BatonWingmanText = "DISABLED";
            AutoBatonChecked = false;
            AutopilotChecked = false;
            AllowButtons = false;

            DisplayTake = false;
            DisplayReset = false;
            DisplayDrop = false;

            EnableAutoBaton = false;
            EnableAutopilot = false;
            EnableBatonWingman = false;

            departureAirport = null;
            flightErrors.Clear();
        }

        private void ResetBaton()
        {
            logger.Log("Reset Baton Pressed", true);
            monitor.ResetBaton();
            SetInitialValues();
            AutopilotChecked = true;
        }

        private void DropBaton()
        {
            if (monitorData.GroundSpeed == 0 || dialog.ShowMessage("Are you sure you wish to drop the baton?", "FS Duenna", DialogButton.YesNo, DialogIcon.Question) == DialogResult.Yes)
            {
                logger.Log("Drop Baton Pressed", true);
                monitor.DropBaton();
            }
        }

        private void TakeBaton()
        {
            logger.Log("Take Baton Pressed", true);
            monitor.TakeBaton();
        }

        private void Monitor_AutoBatonDisarmed(object sender, EventArgs e)
        {
            logger.Log("AutoBaton Disarmed", true);
            AutoBatonChecked = false;
        }

        private void ConnectToFS()
        {
            logger.Log("Connecting to Flight Simulator", true);

            try
            {
                monitor.Start();
                DisplayConnect = false;
                EnableAutoBaton = true;
                EnableAutopilot = true;
                AutopilotChecked = true;
            }
            catch (FlightSimulatorException ex)
            {
                ShowError = true;
                ErrorMsg = string.Format(CONNECT_ERROR_TEXT, ex.Message);
                logger.LogError(ex);
            }
        }

        private void AutopilotSet(bool autopilot)
        {
            logger.Log("Autopilot set to " + autopilot, true);
            monitor.SetDisableAutopilot(!autopilot);
        }

        private void AutoBatonSet(bool autobaton)
        {
            logger.Log("AutoBaton set to " + autobaton, true);
            monitor.SetAutoBaton(autobaton);
        }

        private void Monitor_ValidationReceived(object sender, ValidationEventArgs e)
        {
            DispatcherHelper.CheckBeginInvokeOnUI(() => {
                if (string.IsNullOrWhiteSpace(e.ValidationText))
                    dialog.ShowError("The validation text file was not generated.\r\nPlease check log file.", "FS Duenna");
                else
                    SaveTextFile(e.ValidationText);

                if (e.ValidationImage == null)
                    dialog.ShowError("The validation image file was not generated.\r\nPlease check log file.", "FS Duenna");
                else
                {
                    SaveGraphicsFile(e.ValidationImage);
                    windowmanager.ShowWindow("Review");
                    MessengerInstance.Send(new NotificationMessage<Image>(e.ValidationImage, "DuennaImage"));
                }

                DisplayReset = true;
            });
        }

        private void SaveGraphicsFile(Image validationImage)
        {
            try
            {
                validationImage.Save(Path.Combine(fileLocation, $@"flightlog_{DateTime.UtcNow.ToString("yyyyMMddHHmmss")}.png"), ImageFormat.Png);
            }
            catch (Exception ex)
            {
                dialog.ShowError("There was an error saving the validation image.\r\n\r\nError : " + ex.Message, "FS Duenna");
                logger.LogError(ex);
            }
        }

        private void SaveTextFile(string validationText)
        {
            try
            {
                var filename = Path.Combine(fileLocation, $@"flightlog_{DateTime.UtcNow.ToString("yyyyMMddHHmmss")}.txt");

                File.WriteAllText(filename, validationText);

                Process.Start(filename);

            }
            catch (Exception ex)
            {
                dialog.ShowError("There was an error saving the validation text.\r\n\r\nError : " + ex.Message, "FS Duenna");
                logger.LogError(ex);
            }
        }

        private void Monitor_DataReceived(object sender, MonitorEventArgs e)
        {
            monitorData = e.Data;

            UpdateFlightData();
            UpdateDuennaFlightErrors();
            ConfigureBatonButtons();

        }

        private void ConfigureBatonButtons()
        {
            switch (monitorData.State)
            {
                case DuennaState.PRE_BATON:
                    if (monitorData.FlightStatus == FlightStatus.VALID)
                        DisplayTake = true;
                    else
                        DisplayTake = false;
                    break;
                case DuennaState.BATON_ARMED:
                    DisplayTake = false;
                    break;
                case DuennaState.BATON_RUNNING:
                    DisplayTake = false;
                    DisplayDrop = true;
                    break;
                case DuennaState.CRASHED:
                    DisplayDrop = false;
                    break;
                case DuennaState.END:
                    DisplayDrop = false;
                    break;
                default:
                    break;
            }


        }

        private void UpdateDuennaFlightErrors()
        {
            foreach (var item in monitorData.Messages)
            {
                if (!flightErrors.Contains(item))
                {
                    logger.Log(item, true);
                    flightErrors.Add(item);
                }
            }

            if (monitorData.State < DuennaState.BATON_RUNNING)
            {
                flightErrors.RemoveAll(x => !monitorData.Messages.Contains(x));
            }

            if (monitorData.State == DuennaState.PRE_BATON)
            {
                DuennaSubStatus = string.Join(",", monitorData.Messages.Take(2).ToArray());
                if (monitorData.Messages.Count == 0)
                    DuennaSubStatus = string.Empty;
            }

            DuennaStatusMessage = flightErrors.Count == 0 ? null : string.Join(Environment.NewLine, flightErrors).TrimEnd('\n');
        }

        private void UpdateFlightData()
        {
            var diff = (DateTime.UtcNow - lastPointUTC).TotalMilliseconds;
            lastPointUTC = DateTime.UtcNow;

            TrackerLocation = $"{monitorData.Position.ToString(true, "s", 1)} at {monitorData.Altitude.TotalFeet:N1} ft - {monitorData.GroundSpeed.TotalKnots:N1} kts";
            TrackerAirportLocation = GetAirport(monitorData.State, monitorData.Position, monitorData.ClosestAirport);
            TrackerAircraft = $"{monitorData.AircraftName} ({monitorData.AircraftEngineCount} {monitorData.AircraftEngineType})";
            TrackerTimeDateUTC = monitorData.FlightSimDateTime.ToLongString();

            Flightsim = monitorData.FlightSimulator;
            ConnectionStatus = $"CONNECTED TO FSUIPC {monitorData.FSUIPCConnected} ({diff:N0} ms)";
            DuennaStatus = GetStatus(monitorData.FlightStatus, monitorData.State);
            FlightStatus = monitorData.FlightStatus;

            EnableAutoBaton = monitorData.State == DuennaState.PRE_BATON && monitorData.FlightStatus == FlightStatus.VALID;
            EnableAutopilot = monitorData.State == DuennaState.PRE_BATON && monitorData.FlightStatus == FlightStatus.VALID;
            //EnableBatonWingman = monitorData.State == DuennaState.PRE_BATON && monitorData.FlightStatus == FlightStatus.VALID;
            AllowButtons = monitorData.State == DuennaState.PRE_BATON;

            if (monitorData.State >= DuennaState.BATON_RUNNING)
            {
                TrackerMaxValues = $"GS: {monitorData.MaxGroundSpeed.TotalKnots:N0} kts / IAS: {monitorData.MaxIndicatedAirSpeed.TotalKnots:N0} kts / ALT: {monitorData.MaxAltitude.TotalFeet:N0} ft / M{monitorData.MaxMach.TotalMACH:0.00}";
                TrackerOverspeed = $"{monitorData.NumOverspeed:N0} Times: {monitorData.OverSpeed.TotalMinutes:00}:{monitorData.OverSpeed.Seconds:00}";
                TrackerInverted = $"{monitorData.NumInverted:N0} Times: {monitorData.Inverted.TotalMinutes:00}:{monitorData.Inverted.Seconds:00}";
                TrackerBaton = $"Grabbed: {monitorData.BatonGrabbed:HH:mm:ss} Time: {monitorData.BatonDuration:hh\\:mm\\:ss} Distance: {monitorData.BatonDistance.TotalNauticalMiles:N1} nm";
                TrackerBatonError = monitorData.NumBatonErrors == 0 ? "NO ERRORS" : $"({monitorData.NumBatonErrors}) ERROR(S)";
                if (monitorData.NumBatonErrors > 0)
                    TrackerError = true;
                if (!string.IsNullOrWhiteSpace(monitorData.LastError))
                    TrackerBatonLine2 = monitorData.LastError;
            }

        }

        private string GetAirport(DuennaState state, GeoPosition position, Airport closest)
        {
            if (departureAirport == null && state == DuennaState.BATON_RUNNING)
                departureAirport = closest;

            if (departureAirport == null)
                return $"{position.DistanceTo(closest.Position).TotalNauticalMiles:N1} nm {position.DirectionFrom(closest.Position)} of {closest.ICAO} ({closest.AirportName})";

            return $"Departed from {departureAirport.ICAO} ({departureAirport.AirportName})";
        }

        private string GetStatus(FlightStatus flightStatus, DuennaState state)
        {
            switch (flightStatus)
            {
                case FlightStatus.VALID:
                    return "FLIGHT VALID";
                case FlightStatus.CAUTION:
                    if (state == DuennaState.BATON_ARMED)
                        return "BATON ARMED";

                    return "POSSIBLE VIOLATION";
                case FlightStatus.INVALID:
                    return "FLIGHT INVALID";
                case FlightStatus.ABORTED:
                    return "FLIGHT ABORTED";
                case FlightStatus.CRASHED:
                    return "FLIGHT CRASHED";
                default:
                    return "NOT CONNECTED";
            }
        }

        private void CloseWindow(ICloseable window)
        {
            if (window != null)
            {
                var result = dialog.ShowMessage(CLOSE_DIALOG_TEXT, DIALOG_CAPTION, DialogButton.YesNo, DialogIcon.Exclamation);
                if (result == DialogResult.Yes)
                {
                    window.Close();
                }
            }
            
        }

    }
}