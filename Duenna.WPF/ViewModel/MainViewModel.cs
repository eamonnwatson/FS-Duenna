using CommonServiceLocator;
using Duenna.WPF.Interfaces;
using Duenna.WPF.Model;
using Duenna.WPF.Services;
using Duenna.WPF.Trackers;
using EW.Duenna;
using EW.Duenna.Enums;
using EW.Duenna.Interfaces;
using EW.FlightSimulator.Common;
using EW.FlightSimulator.Common.Connector;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;
using EW.FlightSimulator.Common.Units;
using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.CommandWpf;
using GalaSoft.MvvmLight.Messaging;
using GalaSoft.MvvmLight.Threading;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;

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
            "  Microsoft Flight Simulator 2004\r\n" +
            "  Microsoft Flight Simulator X\r\n" +
            "  Microosft Flight Simulator X : Steam Edition\r\n" +
            "  Lockheed Martin Prepar3D v2\r\n" +
            "  Lockheed Martin Prepar3D v3\r\n" +
            "  Lockheed Martin Prepar3D v4\r\n" +
            "  Lockheed Martin Prepar3D v5\r\n\r\n" +
            "Also please be sure you are using the correct version of FSUIPC (available at http://www.schiratti.com/dowson.html)\r\n  Version 3.999z is required for FS2004\r\n" +
            "  Version 4.950 is minimum required for FSX/FSX-SE/P3D V2/V3\r\n" + 
            "  Version 5.1 is minimum required for P3D V4\r\n" +
            "  Version 6.0 is minimum required for P3D V5\r\n\r\n" +
            "Error Message : {0}";
        private const string DATETIME_SYNC_ERROR = "There was an error syncing the date/time.\r\n\r\nError : {0}";
        private const string FUEL_TOPUP_ERROR = "There was an error topping up the fuel.\r\n\r\nError : {0}";
        private const string INI_FILE_UNABLE_READ = "Unable to read {0}, please select a new file";

        private readonly IMonitor monitor;
        private readonly IDialogService dialog;
        private readonly IWindowManager windowmanager;
        private readonly ISettingsService settingsService;
        private readonly FSDuennaComTracker fSDuennaComTracker;
        private readonly FSDuennaSoftwareTracker fSDuennaSoftwareTracker;

        private Airport departureAirport;
        private DateTime lastPointUTC;
        private MonitorData monitorData;
        private List<string> flightErrors = new List<string>();
        private ILogger logger = NullLogger.Instance;
        private string fileLocation;
        private string flightID;

        public MainViewDataModel Data { get; }
        public MainViewCommandModel Commands { get; }

        /// <summary>
        /// Initializes a new instance of the MainViewModel class.
        /// </summary>
        public MainViewModel(IMonitor inMonitor, 
                             IDialogService ds, 
                             IWindowManager wm, 
                             ISettingsService settingsService,
                             FSDuennaComTracker tracker,
                             FSDuennaSoftwareTracker secondTracker)
        {
            monitor = inMonitor;
            dialog = ds;
            windowmanager = wm;
            this.settingsService = settingsService;
            fileLocation = this.settingsService.Settings.FileOutputLocation;
            fSDuennaComTracker = tracker;
            fSDuennaSoftwareTracker = secondTracker;
            Data = new MainViewDataModel();
            Commands = new MainViewCommandModel();

            if (!IsInDesignMode)
                VMSetup();
        }

        /// <summary>
        /// Sets up the viewmodel on initial load (only run during full executing, not during design time)
        /// </summary>
        private void VMSetup()
        {
            Messenger.Default.Register<NotificationMessage>(this, e => { if (e.Notification.Equals("CLEANUP")) Cleanup(); });

            // Attach Logger
            logger = ServiceLocator.Current.GetInstance<ILogger>();
            monitor.AttachLogger(logger);

            var ver = Assembly.GetExecutingAssembly().GetName(false).Version;

            // Setup tracker
            monitor.AddTracker(fSDuennaComTracker);
            monitor.AddTracker(fSDuennaSoftwareTracker);
            fSDuennaComTracker.DuennaVersion = ver;
            fSDuennaComTracker.EventHash = settingsService.Settings.TrackingEventHash;
            fSDuennaComTracker.EventName = settingsService.Settings.TrackingEventName;
            fSDuennaComTracker.Password = settingsService.Settings.TrackingPassword;
            fSDuennaComTracker.ServerPrivate = settingsService.Settings.PrivateTracking;
            fSDuennaComTracker.TeamName = settingsService.Settings.TrackingTeam;
            fSDuennaComTracker.TrackingEnabled = settingsService.Settings.EnableFlightTracking;
            fSDuennaComTracker.Username = settingsService.Settings.TrackingUsername;
            fSDuennaComTracker.AddLogger(logger);
            fSDuennaSoftwareTracker.AddLogger(logger);

            // Setup events
            monitor.DataReceived += Monitor_DataReceived;
            monitor.ValidationReceived += Monitor_ValidationReceived;
            monitor.AutoBatonDisarmed += Monitor_AutoBatonDisarmed;
            monitor.AddDelegate(SetupFSDuennaSoftwareTracker);
            
            // Set Title
            Data.TextVersion = $"FS Duenna V{ver.Major}.{ver.Minor}";
#if BETA
            Data.TextVersion += " BETA";
#elif RC
            Data.TextVersion += " RC";
#endif
            departureAirport = null;
            flightErrors.Clear();

            SetupCommands();

            Data.DisplaySettingsButton = true;

            if (settingsService.Settings.ConnectAutomatically)
                ConnectToFS();
            else
                Data.DisplayConnectButton = true;

        }

        private void SetupFSDuennaSoftwareTracker()
        {
            fSDuennaSoftwareTracker.EventName = fSDuennaComTracker.EventName;
            fSDuennaSoftwareTracker.HasBaton = fSDuennaComTracker.HasBaton;
            fSDuennaSoftwareTracker.TeamName = fSDuennaComTracker.TeamName;
            fSDuennaSoftwareTracker.Username = fSDuennaComTracker.Username;
            fSDuennaSoftwareTracker.TrackingEnabled = fSDuennaComTracker.TrackingEnabled;
        }


        /// <summary>
        /// Sets up the command objects to react to button presses
        /// </summary>
        private void SetupCommands()
        {
            Commands.AboutCommand = new RelayCommand(() => windowmanager.ShowModalDialog("About"));
            Commands.AutoBatonCommand = new RelayCommand<bool>(AutoBatonSet);
            Commands.AutopilotCommand = new RelayCommand<bool>(AutopilotSet);
            Commands.BatonWingmanCommand = new RelayCommand<bool>(BatonWingmanSet);
            Commands.CloseCommand = new RelayCommand<ICloseable>(CloseWindow);
            Commands.ConnectCommand = new RelayCommand(ConnectToFS);
            Commands.DropCommand = new RelayCommand(DropBaton);
            Commands.ResetCommand = new RelayCommand(ResetBaton);
            Commands.SettingsCommand = new RelayCommand(ShowSettings);
            Commands.SyncDateTimeCommand = new RelayCommand(SyncDateTime);
            Commands.TakeCommand = new RelayCommand(TakeBaton);
            Commands.TopUpFuelCommand = new RelayCommand(TopUpFuel);
            Commands.FlightLinkCommand = new RelayCommand(OpenFlightLink);
        }

        #region Events

        /// <summary>
        /// When baton ends or if a violation happens while baton is armed, this event is automatically fired.
        /// Will set the toggle switches for auto baton and baton wingman to disarmed and set the tracker to does not have baton.
        /// </summary>
        /// <param name="sender">The sender that invoked this event</param>
        /// <param name="e">Event arguments</param>
        private void Monitor_AutoBatonDisarmed(object sender, EventArgs e)
        {
            logger.Log("AutoBaton Disarmed", true);
            Data.CheckedAutoBaton = false;
            Data.CheckedBatonWingman = false;
            fSDuennaComTracker.HasBaton = false;
        }

        private void Monitor_DataReceived(object sender, MonitorEventArgs e)
        {
            monitorData = e.Data;
            Debug.Print(DateTime.UtcNow + " Data Received");
            UpdateFlightData();
            UpdateNavButtons();
            UpdateMainButtons();
            UpdateToggleButtons();

        }

        private void Monitor_ValidationReceived(object sender, ValidationEventArgs e)
        {
            DispatcherHelper.CheckBeginInvokeOnUI(() => {
                if (string.IsNullOrWhiteSpace(e.ValidationText))
                    dialog.ShowError("The validation text file was not generated.\r\nPlease check log file.", "FS Duenna");
                else
                {
                    var returnText = fSDuennaComTracker.UpdateTextOutput(e.ValidationText);
                    SaveTextFile(returnText);
#pragma warning disable CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
                    fSDuennaComTracker.SendTextOutput(returnText.Replace('°','*'));
#pragma warning restore CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
                }

                if (e.ValidationImage == null)
                    dialog.ShowError("The validation image file was not generated.\r\nPlease check log file.", "FS Duenna");
                else
                {
                    var returnImage = fSDuennaComTracker.UpdateImageOutput(e.ValidationImage);
                    SaveGraphicsFile(returnImage);
                    windowmanager.ShowWindow("Review");
                    MessengerInstance.Send(new NotificationMessage<Image>(returnImage, "DuennaImage"));
#pragma warning disable CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
                    fSDuennaComTracker.SendImageOutput(returnImage);
#pragma warning restore CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
                }

                Data.DisplayResetButton = true;
            });
        }

        #endregion

        /// <summary>
        /// Will display the Settings window as a modal dialog.
        /// </summary>
        private void ShowSettings()
        {
            Data.CheckedAutoBaton = false;
            AutoBatonSet(false);
            windowmanager.ShowModalDialog("Settings");
        }
        
        /// <summary>
        /// Syncs Flight Simulator's date/time to the system's date/time UTC 
        /// </summary>
        private void SyncDateTime()
        {
            try
            {
                monitor.SyncDateTime();
            }
            catch (Exception ex)
            {
                logger.LogError(ex);
                dialog.ShowError(string.Format(DATETIME_SYNC_ERROR, ex.Message), DIALOG_CAPTION);
            }
        }

        /// <summary>
        /// Tops up Flight Simulators fuel level to 100%
        /// </summary>
        private void TopUpFuel()
        {
            try
            {
                monitor.TopUpFuel();
            }
            catch (Exception ex)
            {
                logger.LogError(ex);
                dialog.ShowError(string.Format(FUEL_TOPUP_ERROR, ex.Message), DIALOG_CAPTION);
            }
        }

        /// <summary>
        /// Opens Flight Link to Fs-Duenna.com
        /// </summary>
        private void OpenFlightLink()
            => Process.Start($"http://fs-duenna.com/flights/ShowFlight.php?flight={flightID}");

        /// <summary>
        /// Sets the autobaton function
        /// </summary>
        /// <param name="autobaton">True / False for Enabled / Diabled.</param>
        private void AutoBatonSet(bool autobaton)
        {
            logger.Log("AutoBaton set to " + autobaton, true);
            monitor.SetAutoBaton(autobaton);
        }

        /// <summary>
        /// Enables/Disables the Flight Simulator built in Autopilot
        /// </summary>
        /// <param name="autopilot">True / False for Enabled / Disabled</param>
        private void AutopilotSet(bool autopilot)
        {
            logger.Log("Autopilot set to " + autopilot, true);
            monitor.SetDisableAutopilot(!autopilot);
        }

        /// <summary>
        /// Called when program ends, cleans up resources used by the main view.
        /// </summary>
        public override void Cleanup()
        {
            // Clean up if needed
            logger.Log("Shutting Down", true);
            monitor.Stop();
            base.Cleanup();
        }

        /// <summary>
        /// Called by Close Function (X in top right hand corner).  Closes application but confirms with the user first.
        /// </summary>
        /// <param name="window">The window object to be closed</param>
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

        /// <summary>
        /// Connects to Flight Simulator through FSUIPC
        /// </summary>
        private void ConnectToFS()
        {
            logger.Log("Connecting to Flight Simulator", true);

            try
            {
                Data.DisplayConnectButton = false;
                monitor.Start();
                Data.DisplayErrorMessage = false;
                Data.EnabledAutoBaton = true;
                Data.EnabledAutoPilot = true;
                Data.CheckedAutoPilot = true;
            }
            catch (FlightSimulatorException ex)
            {
                Data.DisplayErrorMessage = true;
                Data.DisplayConnectButton = true;
                Data.TextErrorMessage = string.Format(CONNECT_ERROR_TEXT, ex.Message);
                logger.LogError(ex);
            }
        }

        /// <summary>
        /// Drops the baton after confirming with the user.
        /// Note: If GroundSpeed is zero no confirmation will be presented.
        /// </summary>
        private void DropBaton()
        {
            if (monitorData.GroundSpeed == 0 || dialog.ShowMessage("Are you sure you wish to drop the baton?", "FS Duenna", DialogButton.YesNo, DialogIcon.Question) == DialogResult.Yes)
            {
                logger.Log("Drop Baton Pressed", true);
                monitor.DropBaton();
            }
        }

        /// <summary>
        /// Gets the airport string used for the Airport Line on the Duenna UI.
        /// Shows departure airport if baton has been captured.
        /// </summary>
        /// <param name="state">The current duenna state (PRE_BATON/ARMED/etc)</param>
        /// <param name="position">The current position of the aircraft</param>
        /// <param name="closest">The closest airport to the aircrafts current position</param>
        /// <returns></returns>
        private string GetAirport(DuennaState state, GeoPosition position, Airport closest)
        {
            if (departureAirport == null && state == DuennaState.BATON_RUNNING)
                departureAirport = closest;

            if (departureAirport == null)
                return $"{position.DistanceTo(closest.Position).TotalNauticalMiles:N1} nm {position.DirectionFrom(closest.Position)} of {closest.ICAO} ({closest.AirportName})";

            return $"Departed from {departureAirport.ICAO} ({departureAirport.AirportName})";
        }

        /// <summary>
        /// Populates the main Status text field on the Duenna.
        /// </summary>
        /// <param name="flightStatus">The current Flight Status</param>
        /// <param name="state">The current duenna state</param>
        /// <returns></returns>
        private string GetStatus(FlightStatus flightStatus, DuennaState state)
        {
            switch (state)
            {
                case DuennaState.PRE_BATON:
                    if (flightStatus == FlightStatus.VALID)
                        return "READY";

                    if (flightStatus == FlightStatus.CAUTION)
                        return "POSSIBLE VIOLATION";

                    return "NOT READY";

                case DuennaState.BATON_ARMED:
                    if (flightStatus == FlightStatus.INVALID)
                        return "NOT READY";

                    return "BATON ARMED";

                case DuennaState.BATON_RUNNING:
                    if (flightStatus == FlightStatus.INVALID)
                        return "FLIGHT INVALID";

                    if (flightStatus == FlightStatus.CAUTION)
                        return "POSSIBLE VIOLATION";

                    return "FLIGHT VALID";

                case DuennaState.CRASHED:
                    return "FLIGHT CRASHED";

                case DuennaState.END:
                    if (flightStatus == FlightStatus.INVALID)
                        return "FLIGHT INVALID";

                    if (flightStatus == FlightStatus.CAUTION)
                        return "POSSIBLE VIOLATION";

                    if (flightStatus == FlightStatus.CRASHED)
                        return "FLIGHT CRASHED";

                    if (flightStatus == FlightStatus.ABORTED)
                        return "FLIGHT ABORTED";

                    return "FLIGHT VALID";
                case DuennaState.CONNECTION_LOST:
                    return "CONNECTION LOST";
                default:
                    return "NOT CONNECTED";
                    
            }
        }

        /// <summary>
        /// Updates the flight data section of the Duenna UI.
        /// </summary>
        private void UpdateFlightData()
        {
            var diff = (DateTime.UtcNow - lastPointUTC).TotalMilliseconds;
            lastPointUTC = DateTime.UtcNow;

            Data.TextTrackerLocation = $"{monitorData.Position.ToString(true, "s", 1)} at {monitorData.Altitude.TotalFeet:N1} ft - {monitorData.GroundSpeed.TotalKnots:N1} kts";
            Data.TextTrackerAirportLocation = GetAirport(monitorData.State, monitorData.Position, monitorData.ClosestAirport);
            Data.TextTrackerAircraft = $"{monitorData.AircraftName} ({monitorData.AircraftEngineCount} {monitorData.AircraftEngineType})";
            Data.TextTrackerTimeDateUTC = monitorData.FlightSimDateTime.ToLongString();

            Data.TextStatusBarFlightsim = monitorData.FlightSimulator;
            Data.TextStatusBarConnection = $"CONNECTED TO FSUIPC {monitorData.FSUIPCConnected} ({diff:N0} ms)";
            Data.TextStatus = GetStatus(monitorData.FlightStatus, monitorData.State);
            Data.StyleFlightStatus = monitorData.FlightStatus;

            if (monitorData.State == DuennaState.BATON_RUNNING)
            {
                Data.TextTrackerMaxValues = $"GS: {monitorData.MaxGroundSpeed.TotalKnots:N0} kts / IAS: {monitorData.MaxIndicatedAirSpeed.TotalKnots:N0} kts / ALT: {monitorData.MaxAltitude.TotalFeet:N0} ft / M{monitorData.MaxMach.TotalMACH:0.00}";
                Data.TextTrackerOverspeed = $"{monitorData.NumOverspeed:N0} Times: {monitorData.OverSpeed:mm\\:ss}";
                Data.TextTrackerInverted = $"{monitorData.NumInverted:N0} Times: {monitorData.Inverted:mm\\:ss}";
                Data.TextTrackerBaton = $"Grabbed: {monitorData.BatonGrabbed:HH:mm:ss} Time: {monitorData.BatonDuration:hh\\:mm\\:ss} Distance: {monitorData.BatonDistance.TotalNauticalMiles:N1} nm";
                Data.TextTrackerNumBatonErrors = monitorData.NumBatonErrors == 0 ? "NO ERRORS" : $"({monitorData.NumBatonErrors}) ERROR(S)";
                if (monitorData.NumBatonErrors > 0)
                    Data.StyleTrackerErrorMessage = true;
                if (!string.IsNullOrWhiteSpace(monitorData.LastError))
                    Data.TextTrackerBatonErrorDescription = monitorData.LastError;
            }

            UpdateDuennaFlightErrors();
        }

        /// <summary>
        /// Updates the toggle button Enabled state if the duenna state is pre-baton otherwise its just disabled.
        /// </summary>
        private void UpdateToggleButtons()
        {
            Data.EnabledAutoBaton = monitorData.State == DuennaState.PRE_BATON && monitorData.FlightStatus <= FlightStatus.CAUTION;
            Data.EnabledBatonWingman = monitorData.State == DuennaState.PRE_BATON && fSDuennaComTracker.TrackingEnabled && monitorData.FlightStatus <= FlightStatus.CAUTION;
            Data.EnabledAutoPilot = monitorData.State == DuennaState.PRE_BATON && monitorData.FlightStatus <= FlightStatus.CAUTION;
        }

        /// <summary>
        /// Updates the status of the main buttons on the UI.
        /// </summary>
        private void UpdateMainButtons()
        {
            switch (monitorData.State)
            {
                case DuennaState.PRE_BATON:
                    if (monitorData.FlightStatus != FlightStatus.INVALID)
                        Data.DisplayTakeButton = true;
                    else
                        Data.DisplayTakeButton = false;
                    break;
                case DuennaState.BATON_ARMED:
                    Data.DisplayTakeButton = false;
                    break;
                case DuennaState.BATON_RUNNING:
                    Data.DisplayTakeButton = false;
                    Data.DisplayDropButton = true;
                    break;
                case DuennaState.CRASHED:
                case DuennaState.END:
                case DuennaState.CONNECTION_LOST:
                    Data.DisplayDropButton = false;
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Updates the visibility of the nav buttons at the top of the duenna.
        /// </summary>
        private void UpdateNavButtons()
        {
            // Only display nav buttons when DuennaState is in Pre Baton
            Data.DisplayNavButtons = monitorData.State == DuennaState.PRE_BATON;

            // Display settings button if panel isn't open and duenna in pre baton
            Data.DisplaySettingsButton = monitorData.State == DuennaState.PRE_BATON;

            // Display flight link button when there is a flight ID
            if (monitorData.State == DuennaState.BATON_RUNNING && 
                fSDuennaComTracker.TrackingEnabled &&
                !string.IsNullOrWhiteSpace(fSDuennaComTracker.Flight_ID))
            {
                Data.DisplayFlightLinkButton = true;
                flightID = fSDuennaComTracker.Flight_ID;
            }
        }

        /// <summary>
        /// User has pressed the Reset button and this resets the duenna state back to a pre_baton state and updates the UI
        /// </summary>
        private void ResetBaton()
        {
            logger.Log("Reset Baton Pressed", true);
            monitor.ResetBaton();
            Data.CheckedAutoPilot = true;
            Data.DisplayResetButton = false;
            Data.ResetData();

            if (monitorData.State == DuennaState.CONNECTION_LOST)
            {
                Data.TextDuennaTooltipMessage = string.Empty;
                Data.TextStatus = "NOT CONNECTED";
                Data.TextSubStatus = string.Empty;
                Data.TextStatusBarConnection = "NOT CONNECTED";
                Data.TextStatusBarFlightsim = "NONE";
                Data.CheckedAutoBaton = false;
                Data.CheckedAutoPilot = false;
                Data.CheckedBatonWingman = false;
                Data.EnabledAutoBaton = false;
                Data.EnabledAutoPilot = false;
                Data.EnabledBatonWingman = false;
                Data.DisplayConnectButton = true;
            }

        }

        /// <summary>
        /// Saves the Validation Image to disk
        /// </summary>
        /// <param name="validationImage">The validation Image object</param>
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

        /// <summary>
        /// Saves the validation text output to disk
        /// </summary>
        /// <param name="validationText">The validation text output object</param>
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

        /// <summary>
        /// Will take the baton when the user presses the Take Baton Button
        /// </summary>
        private void TakeBaton()
        {
            logger.Log("Take Baton Pressed", true);
            monitor.TakeBaton();
        }

        /// <summary>
        /// Outputs the Error information on the Status bar as well as in the flight information section.
        /// </summary>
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
                var substatus =  string.Join(",", monitorData.Messages.Take(2).Select(a => 
                    {
                        if (a.Contains('\n'))
                            a = a.Substring(0, a.IndexOf('\n'));

                        if (a.Contains('\r'))
                            a = a.Substring(0, a.IndexOf('\r'));

                        return a;
                    }).ToArray());

                if (substatus.Contains('\n'))
                    substatus = substatus.Substring(0, substatus.IndexOf('\n'));

                Data.TextSubStatus = substatus.TrimEnd('\n').TrimEnd('\r');

                if (monitorData.Messages.Count == 0)
                    Data.TextSubStatus = string.Empty;
            }
            else
            {
                Data.TextSubStatus = string.Empty;
            }

            Data.TextDuennaTooltipMessage = flightErrors.Count == 0 ? null : string.Join(Environment.NewLine, flightErrors).TrimEnd('\n').TrimEnd('\r');
        }

        /// <summary>
        /// Updates the tracker with the baton/wingman flag.
        /// </summary>
        /// <param name="toggle">True / False to toggle the baton/wingman flag on the fs-duenna.com tracker.</param>
        private void BatonWingmanSet(bool toggle)
        {
            fSDuennaComTracker.HasBaton = toggle;
        }
        
    }
}