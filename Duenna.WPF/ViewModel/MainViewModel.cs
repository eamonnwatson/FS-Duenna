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
using Microsoft.Practices.ServiceLocation;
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
            "  Microsoft Flight Simulator 2004\r\n  Microsoft Flight Simulator X\r\n  Microosft Flight Simulator X : Steam Edition\r\n  Lockheed Martin Prepar3D v2\r\n  Lockheed Martin Prepar3D v3\r\n  Lockheed Martin Prepar3D v4\r\n\r\n" +
            "Also please be sure you are using the correct version of FSUIPC (available at http://www.schiratti.com/dowson.html)\r\n  Version 3.999z is required for FS2004\r\n  Version 4.950 is minimum required for FSX/FSX-SE/P3D V2/V3\r\n" + 
            "  Version 5.1 is minimum required for P3D V4\r\n\r\n" +
            "Error Message : {0}";
        private const string DATETIME_SYNC_ERROR = "There was an error syncing the date/time.\r\n\r\nError : {0}";
        private const string FUEL_TOPUP_ERROR = "There was an error topping up the fuel.\r\n\r\nError : {0}";
        private const string INI_FILE_UNABLE_READ = "Unable to read {0}, please select a new file";
        private const string FOLDER_UNABLE_READ = "Unable to read folder {0}, please select a new folder";

        private readonly IMonitor monitor;
        private readonly IDialogService dialog;
        private readonly IWindowManager windowmanager;
        private readonly IOService ioService;
        private readonly ISettingsService settingsService;
        private Airport departureAirport;
        private DateTime lastPointUTC;
        private MonitorData monitorData;
        private List<string> flightErrors = new List<string>();
        private ILogger logger = NullLogger.Instance;
        private string fileLocation;
        private FSDuennaComTracker fSDuennaComTracker;

        public MainViewDataModel Data { get; }
        public MainViewSettingsModel Settings { get; }
        public MainViewCommandModel Commands { get; }

        /// <summary>
        /// Initializes a new instance of the MainViewModel class.
        /// </summary>
        public MainViewModel(IMonitor inMonitor, IDialogService ds, IWindowManager wm, IOService io, ISettingsService settingsService)
        {
            monitor = inMonitor;
            dialog = ds;
            windowmanager = wm;
            ioService = io;
            this.settingsService = settingsService;
            fileLocation = this.settingsService.Settings.FileOutputLocation;
            fSDuennaComTracker = new FSDuennaComTracker();
            Data = new MainViewDataModel();
            Settings = new MainViewSettingsModel();
            Commands = new MainViewCommandModel();

            if (!IsInDesignMode)
                VMSetup();
        }

        private void AutoBatonSet(bool autobaton)
        {
            logger.Log("AutoBaton set to " + autobaton, true);
            monitor.SetAutoBaton(autobaton);
        }

        private void AutopilotSet(bool autopilot)
        {
            logger.Log("Autopilot set to " + autopilot, true);
            monitor.SetDisableAutopilot(!autopilot);
        }

        public override void Cleanup()
        {
            // Clean up if needed
            logger.Log("Shutting Down", true);
            monitor.Stop();
            base.Cleanup();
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

        private void ConfigureBatonButtons()
        {
            switch (monitorData.State)
            {
                case DuennaState.PRE_BATON:
                    if (monitorData.FlightStatus != FlightStatus.INVALID && !Settings.DisplaySettingsPanel)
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
                    Data.DisplayDropButton = false;
                    break;
                case DuennaState.END:
                    Data.DisplayDropButton = false;
                    break;
                default:
                    break;
            }


        }

        private void ConnectToFS()
        {
            if (Settings.DisplaySettingsPanel)
                return;

            logger.Log("Connecting to Flight Simulator", true);

            try
            {
                monitor.Start();
                Data.DisplayConnectButton = false;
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

        private void DropBaton()
        {
            if (monitorData.GroundSpeed == 0 || dialog.ShowMessage("Are you sure you wish to drop the baton?", "FS Duenna", DialogButton.YesNo, DialogIcon.Question) == DialogResult.Yes)
            {
                logger.Log("Drop Baton Pressed", true);
                monitor.DropBaton();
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

            UpdateFlightData();
            UpdateDuennaFlightErrors();
            ConfigureBatonButtons();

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
                    fSDuennaComTracker.SendTextOutput(returnText);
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

        private void ResetBaton()
        {
            logger.Log("Reset Baton Pressed", true);
            monitor.ResetBaton();
            Data.CheckedAutoPilot = true;
            Data.DisplayResetButton = false;
            Data.ResetData();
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

        private void TakeBaton()
        {
            if (Settings.DisplaySettingsPanel)
                return;

            logger.Log("Take Baton Pressed", true);
            monitor.TakeBaton();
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
                var substatus =  string.Join(",", monitorData.Messages.Take(2).Select(a => 
                    {
                        if (a.Contains('\n'))
                            return a.Substring(0, a.IndexOf('\n'));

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

            Data.EnabledAutoBaton = monitorData.State == DuennaState.PRE_BATON && monitorData.FlightStatus != FlightStatus.INVALID && !Settings.DisplaySettingsPanel;
            Data.EnabledBatonWingman = monitorData.State == DuennaState.PRE_BATON && monitorData.FlightStatus != FlightStatus.INVALID && !Settings.DisplaySettingsPanel && fSDuennaComTracker.TrackingEnabled;
            Data.EnabledAutoPilot = monitorData.State == DuennaState.PRE_BATON && monitorData.FlightStatus != FlightStatus.INVALID && !Settings.DisplaySettingsPanel;
            Data.DisplayNavButtons = monitorData.State == DuennaState.PRE_BATON;
            Data.DisplaySettingsButton = monitorData.State == DuennaState.PRE_BATON && !Settings.DisplaySettingsPanel;

            if (monitorData.State > DuennaState.PRE_BATON && Settings.DisplaySettingsPanel)
                Settings.DisplaySettingsPanel = false;

            if (monitorData.State >= DuennaState.BATON_RUNNING)
            {
                Data.TextTrackerMaxValues = $"GS: {monitorData.MaxGroundSpeed.TotalKnots:N0} kts / IAS: {monitorData.MaxIndicatedAirSpeed.TotalKnots:N0} kts / ALT: {monitorData.MaxAltitude.TotalFeet:N0} ft / M{monitorData.MaxMach.TotalMACH:0.00}";
                Data.TextTrackerOverspeed = $"{monitorData.NumOverspeed:N0} Times: {monitorData.OverSpeed.TotalMinutes:00}:{monitorData.OverSpeed.Seconds:00}";
                Data.TextTrackerInverted = $"{monitorData.NumInverted:N0} Times: {monitorData.Inverted.TotalMinutes:00}:{monitorData.Inverted.Seconds:00}";
                Data.TextTrackerBaton = $"Grabbed: {monitorData.BatonGrabbed:HH:mm:ss} Time: {monitorData.BatonDuration:hh\\:mm\\:ss} Distance: {monitorData.BatonDistance.TotalNauticalMiles:N1} nm";
                Data.TextTrackerNumBatonErrors = monitorData.NumBatonErrors == 0 ? "NO ERRORS" : $"({monitorData.NumBatonErrors}) ERROR(S)";
                if (monitorData.NumBatonErrors > 0)
                    Data.StyleTrackerErrorMessage = true;
                if (!string.IsNullOrWhiteSpace(monitorData.LastError))
                    Data.TextTrackerBatonErrorDescription = monitorData.LastError;
            }

        }

        private void VMSetup()
        {
            Messenger.Default.Register<NotificationMessage>(this, e => { if (e.Notification.Equals("CLEANUP")) Cleanup(); });

            logger = ServiceLocator.Current.GetInstance<ILogger>();
            monitor.AttachLogger(logger);
            monitor.AddTracker(fSDuennaComTracker);

            var ver = Assembly.GetExecutingAssembly().GetName(false).Version;

            // Setup tracker
            fSDuennaComTracker.DuennaVersion = ver;
            fSDuennaComTracker.EventHash = settingsService.Settings.TrackingEventHash;
            fSDuennaComTracker.EventName = settingsService.Settings.TrackingEventName;
            fSDuennaComTracker.Password = settingsService.Settings.TrackingPassword;
            fSDuennaComTracker.ServerPrivate = settingsService.Settings.PrivateTracking;
            fSDuennaComTracker.TeamName = settingsService.Settings.TrackingTeam;
            fSDuennaComTracker.TrackingEnabled = settingsService.Settings.EnableFlightTracking;
            fSDuennaComTracker.Username = settingsService.Settings.TrackingUsername;
            fSDuennaComTracker.AddLogger(logger);


            monitor.DataReceived += Monitor_DataReceived;
            monitor.ValidationReceived += Monitor_ValidationReceived;
            monitor.AutoBatonDisarmed += Monitor_AutoBatonDisarmed;
            

            Data.TextVersion = $"FS Duenna V{ver.Major}.{ver.Minor}";
#if BETA
            Data.TextVersion += " BETA";
#endif

            Commands.AboutCommand = new RelayCommand(() => windowmanager.ShowModalDialog("About"));
            Commands.AutoBatonCommand = new RelayCommand<bool>(AutoBatonSet);
            Commands.AutopilotCommand = new RelayCommand<bool>(AutopilotSet);
            Commands.BatonWingmanCommand = new RelayCommand<bool>(BatonWingmanSet);
            Commands.CloseCommand = new RelayCommand<ICloseable>(CloseWindow);
            Commands.ConnectCommand = new RelayCommand(ConnectToFS);
            Commands.DropCommand = new RelayCommand(DropBaton);
            Commands.ResetCommand = new RelayCommand(ResetBaton);
            Commands.SettingsCommand = new RelayCommand(ShowSettings);
            Commands.SettingsCancelCommand = new RelayCommand(CancelSettings);
            Commands.SettingsOKCommand = new RelayCommand(SaveSettings);
            Commands.SettingsOutputFolderCommand = new RelayCommand(SetupOutputFolder);
            Commands.SyncDateTimeCommand = new RelayCommand(() =>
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
                });
            Commands.TakeCommand = new RelayCommand(TakeBaton);
            Commands.TopUpFuelCommand = new RelayCommand(() =>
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
                });

            departureAirport = null;
            flightErrors.Clear();

            Data.DisplaySettingsButton = true;

            if (settingsService.Settings.ConnectAutomatically)
                ConnectToFS();
            else
                Data.DisplayConnectButton = true;
            
        }

        private void BatonWingmanSet(bool toggle)
        {
            fSDuennaComTracker.HasBaton = toggle;
        }

        private void CancelSettings()
        {
            Settings.DisplaySettingsPanel = false;
            Data.DisplaySettingsButton = true;
        }

        private async void ShowSettings()
        {
            Data.DisplaySettingsButton = false;
            Data.EnabledAutoBaton = false;
            Data.EnabledAutoPilot = false;

            Settings.CheckboxConnectAutomatically = settingsService.Settings.ConnectAutomatically;
            Settings.CheckboxVerboseMode = settingsService.Settings.VerboseLogging;
            Settings.TextOutputLocation = settingsService.Settings.FileOutputLocation;
            Settings.CheckboxEnableTracking = settingsService.Settings.EnableFlightTracking;
            Settings.CheckboxPrivateTracking = settingsService.Settings.PrivateTracking;
            Settings.TextUsername = settingsService.Settings.TrackingUsername;
            Settings.TextPassword = settingsService.Settings.TrackingPassword;
            Messenger.Default.Send(new PasswordNotification() { Password = Settings.TextPassword });
            Settings.DuennaEvents.Clear();
            Settings.DuennaTeams.Clear();

            Settings.DisplaySettingsPanel = true;
            try
            {
                var events = await fSDuennaComTracker.GetEvents();
                var teams = await fSDuennaComTracker.GetTeams();

                foreach (var item in events)
                {
                    Settings.DuennaEvents.Add(item);
                }

                foreach (var item in teams)
                {
                    Settings.DuennaTeams.Add(item);
                }

                Settings.SelectedEvent = events.FirstOrDefault(a => a.Hash == settingsService.Settings.TrackingEventHash);
                Settings.TextSelectedTeam = settingsService.Settings.TrackingTeam;

            }
            catch (Exception ex)
            {
                Settings.DuennaEvents.Clear();
                Settings.DuennaTeams.Clear();
                Settings.DuennaError = true;

                logger.LogError(ex);
                dialog.ShowError("There was an error getting the Duenna Teams / Events from fs-duenna.com. Those settings will not be saved.", DIALOG_CAPTION);
            }

        }

        private async void SaveSettings()
        {
            List<string> errorOutput = new List<string>();

            if (string.IsNullOrWhiteSpace(Settings.TextOutputLocation))
                errorOutput.Add("File Output Location cannot be blank");

            if (Settings.CheckboxEnableTracking)
            {
                if (string.IsNullOrWhiteSpace(Settings.TextUsername))
                    errorOutput.Add("Please enter a username");
                if (string.IsNullOrWhiteSpace(Settings.TextPassword))
                    errorOutput.Add("Please enter a password");
                if (Settings.SelectedEvent == null)
                    errorOutput.Add("Please Select an Event");
                if (string.IsNullOrWhiteSpace(Settings.TextSelectedTeam))
                    errorOutput.Add("Please Select a team");
            }

            if (errorOutput.Count > 0)
            {
                dialog.ShowError("There was an error saving your settings\r\n\r\nErrors:\r\n" + string.Join(Environment.NewLine, errorOutput.ToArray()), DIALOG_CAPTION);
                return;
            }

            if (!System.Extensions.CheckDirectoryAccess(Settings.TextOutputLocation))
            {
                dialog.ShowError(string.Format(FOLDER_UNABLE_READ, Settings.TextOutputLocation), DIALOG_CAPTION);
                return;
            }

            if (!Settings.DuennaError)
            {
                var ver = Assembly.GetExecutingAssembly().GetName(false).Version;

                if (Settings.CheckboxEnableTracking)
                {
                    try
                    {
                        var check = await fSDuennaComTracker.ValidateSettings(Settings.TextUsername, Settings.TextPassword, Settings.SelectedEvent.Hash, ver);
                    }
                    catch (TrackingException ex)
                    {
                        logger.LogError(ex);
                        dialog.ShowError("There was an error validating.\r\n\r\nError : " + ex.Message, DIALOG_CAPTION);
                        return;
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex);
                        dialog.ShowError("There was an error validating. Please try again later.", DIALOG_CAPTION);
                        return;
                    }
                }

                settingsService.Settings.EnableFlightTracking = Settings.CheckboxEnableTracking;
                settingsService.Settings.PrivateTracking = Settings.CheckboxPrivateTracking;
                settingsService.Settings.TrackingUsername = Settings.TextUsername;
                settingsService.Settings.TrackingPassword = Settings.TextPassword;
                settingsService.Settings.TrackingTeam = Settings.TextSelectedTeam;
                settingsService.Settings.TrackingEventHash = Settings.SelectedEvent.Hash;
                settingsService.Settings.TrackingEventName = Settings.SelectedEvent.Name;

                fSDuennaComTracker.Username = Settings.TextUsername;
                fSDuennaComTracker.Password = Settings.TextPassword;
                fSDuennaComTracker.TrackingEnabled = Settings.CheckboxEnableTracking;
                fSDuennaComTracker.ServerPrivate = Settings.CheckboxPrivateTracking;
                fSDuennaComTracker.TeamName = Settings.TextSelectedTeam;
                fSDuennaComTracker.DuennaVersion = ver;
                fSDuennaComTracker.EventHash = Settings.SelectedEvent.Hash;
                fSDuennaComTracker.EventName = Settings.SelectedEvent.Name;
            }

            if (!settingsService.Settings.FileOutputLocation.Equals(Settings.TextOutputLocation, StringComparison.InvariantCultureIgnoreCase))
                dialog.ShowMessage("Output Location changes will take effect when applciation is restarted.", DIALOG_CAPTION, DialogButton.OK, DialogIcon.Information);

            settingsService.Settings.ConnectAutomatically = Settings.CheckboxConnectAutomatically;
            settingsService.Settings.VerboseLogging = Settings.CheckboxVerboseMode;
            settingsService.Settings.FileOutputLocation = Settings.TextOutputLocation;

            try
            {
                settingsService.SaveSettings();
                logger.Log("Settings Updated", true);
                Settings.DisplaySettingsPanel = false;
                logger.Verbose = Settings.CheckboxVerboseMode;
                Data.DisplaySettingsButton = true;
            }
            catch (Exception ex)
            {
                dialog.ShowError($"There was an error saving settings.\r\n\r\nError : {ex.Message}", DIALOG_CAPTION);
            }
        }

        private void SetupOutputFolder()
        {
            var newfolder = ioService.ShowFolderBrowserWindow();

            if (!string.IsNullOrWhiteSpace(newfolder))
                Settings.TextOutputLocation = newfolder;

        }

    }
}