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
        }

        private void VMSetup()
        {
            monitor.DataReceived += Monitor_DataReceived;
            monitor.ValidationReceived += Monitor_ValidationReceived;

            var ver = Assembly.GetExecutingAssembly().GetName(false).Version;
            DisplayVersion = $"FS Duenna V{ver.Major}";

            CloseCommand = new RelayCommand<ICloseable>(CloseWindow);
            ConnectCommand = new RelayCommand(ConnectToFS);
            AutoBatonCommand = new RelayCommand<bool>(AutoBatonSet);
            AutopilotCommand = new RelayCommand<bool>(AutopilotSet);
            TopUpFuelCommand = new RelayCommand(() => monitor.TopUpFuel());
            SyncDateTimeCommand = new RelayCommand(() => monitor.SyncDateTime());
            AboutCommand = new RelayCommand(() => windowmanager.ShowModalDialog("About"));


            TrackerAircraft = "NO ACTIVE FLIGHT";
            TrackerAirportLocation = "NO ACTIVE FLIGHT";
            TrackerBaton = "NO ACTIVE FLIGHT";
            TrackerInverted = "NO ACTIVE FLIGHT";
            TrackerLocation = "NO ACTIVE FLIGHT";
            TrackerMaxValues = "NO ACTIVE FLIGHT";
            TrackerOverspeed = "NO ACTIVE FLIGHT";
            TrackerTimeDateUTC = "NO ACTIVE FLIGHT";
            TrackerBatonError = "NO ERRORS";
            ConnectionStatus = "NOT CONNECTED";
            BatonWingmanText = "NONE";
            AutoBatonChecked = false;
            AutopilotChecked = false;
            AllowButtons = false;

            DisplayConnect = true;
            DisplayTake = false;

            EnableAutoBaton = false;
            EnableAutopilot = false;
            EnableBatonWingman = false;
        }

        private void ConnectToFS()
        {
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
            }
        }

        private void AutopilotSet(bool autopilot)
        {
            monitor.SetDisableAutopilot(!autopilot);
        }

        private void AutoBatonSet(bool autobaton)
        {
            monitor.SetAutoBaton(autobaton);
        }

        private void Monitor_ValidationReceived(object sender, ValidationEventArgs e)
        {

        }

        private void Monitor_DataReceived(object sender, MonitorEventArgs e)
        {
            monitorData = e.Data;

            UpdateFlightData();
            UpdateDuennaFlightErrors();

            AllowButtons = monitorData.State < DuennaState.BATON_ARMED;


        }

        private void UpdateDuennaFlightErrors()
        {
            if (monitorData.Messages.Count > 0)
            {
                if (monitorData.State < DuennaState.BATON_RUNNING)
                {
                    foreach (var item in monitorData.Messages)
                    {
                        if (!flightErrors.Contains(item))
                            flightErrors.Add(item);
                    }
                }
            }

            if (monitorData.State < DuennaState.BATON_RUNNING)
            {
                flightErrors.RemoveAll(x => !monitorData.Messages.Contains(x));
            }

            DuennaStatusMessage = string.Join(Environment.NewLine, flightErrors);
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

            if (monitorData.State >= DuennaState.BATON_RUNNING)
            {
                TrackerMaxValues = $"GS: {monitorData.MaxGroundSpeed.TotalKnots:N0} kts / IAS: {monitorData.MaxIndicatedAirSpeed.TotalKnots:N0} kts / ALT: {monitorData.MaxAltitude.TotalFeet:N0} ft / MACH: M{monitorData.MaxMach.TotalMACH:0.00}";
                TrackerOverspeed = $"{monitorData.NumOverspeed:N0} Times: {monitorData.OverSpeed.TotalMinutes:N0}:{monitorData.OverSpeed.Seconds}";
                TrackerInverted = $"{monitorData.NumInverted:N0} Times: {monitorData.Inverted.TotalMinutes:N0}:{monitorData.Inverted.Seconds}";
                TrackerBaton = $"Grabbed: {monitorData.BatonGrabbed:HH:mm:ss} Time: {monitorData.BatonDuration:hh//:mm//:ss} Distance: {monitorData.BatonDistance.TotalNauticalMiles:N1} nm";
                TrackerBatonError = monitorData.NumBatonErrors == 0 ? "NO ERRORS" : $"({monitorData.NumBatonErrors}) ERROR(S)";
                if (monitorData.NumBatonErrors > 0)
                    TrackerError = true;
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