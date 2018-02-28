using Duenna.WPF.Interfaces;
using Duenna.WPF.Services;
using EW.Duenna.Interfaces;
using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.CommandWpf;
using System.Reflection;
using System;
using EW.Duenna;
using EW.Duenna.Enums;

namespace Duenna.WPF.ViewModel
{
    /// <summary>
    /// This class contains properties that the main View can data bind to.
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private const string DIALOG_CAPTION = "FS Duenna";
        private const string CLOSE_DIALOG_TEXT = "Closing Application\r\n\r\nAre you sure you wish to terminate the application?";

        private readonly IMonitor monitor;
        private readonly IDialogService dialog;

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

        public RelayCommand<ICloseable> CloseCommand { get; private set; }
        public RelayCommand<bool> AutoBatonCommand { get; private set; }
        public RelayCommand<bool> AutopilotCommand { get; private set; }
        
        /// <summary>
        /// Initializes a new instance of the MainViewModel class.
        /// </summary>
        public MainViewModel(IMonitor inMonitor, IDialogService ds)
        {
            monitor = inMonitor;
            dialog = ds;

            VMSetup();
        }

        public override void Cleanup()
        {
            // Clean up if needed

            base.Cleanup();
        }

        private void VMSetup()
        {
            monitor.DataReceived += Monitor_DataReceived;
            monitor.ValidationReceived += Monitor_ValidationReceived;

            var ver = Assembly.GetExecutingAssembly().GetName(false).Version;
            DisplayVersion = $"FS Duenna V{ver.Major}";

            CloseCommand = new RelayCommand<ICloseable>(CloseWindow);
            AutoBatonCommand = new RelayCommand<bool>(AutoBatonSet);
            AutopilotCommand = new RelayCommand<bool>(AutopilotSet);

            TrackerAircraft = "NO ACTIVE FLIGHT";
            TrackerAirportLocation = "NO ACTIVE FLIGHT";
            TrackerBaton = "NO ACTIVE FLIGHT";
            TrackerInverted = "NO ACTIVE FLIGHT";
            TrackerLocation = "NO ACTIVE FLIGHT";
            TrackerMaxValues = "NO ACTIVE FLIGHT";
            TrackerOverspeed = "NO ACTIVE FLIGHT";
            TrackerTimeDateUTC = "NO ACTIVE FLIGHT";
            TrackerBatonError = "NO ACTIVE FLIGHT";
            BatonWingmanText = "NONE";
            AutoBatonChecked = false;
            AutopilotChecked = true;
            AllowButtons = false;

            monitor.Start();
            DisplayConnect = false;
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
            var data = e.Data;

            TrackerLocation = $"{data.Position.ToString(true, "s", 1)} at {data.Altitude.TotalFeet:N1} ft - {data.GroundSpeed.TotalKnots:N1} kts";
            TrackerAircraft = $"{data.AircraftName} ({data.AircraftEngineCount} {data.AircraftEngineType})";
            Flightsim = data.FlightSimulator;
            ConnectionStatus = $"CONNECTED TO FSUIPC {data.FSUIPCConnected} ({data.WatchDog} ms)";
            DuennaStatus = GetStatus(data.FlightStatus, data.State);
            FlightStatus = data.FlightStatus;
            TrackerAirportLocation = $"{data.Position.DistanceTo(data.ClosestAirport.Position).TotalNauticalMiles:N1} nm {data.Position.DirectionFrom(data.ClosestAirport.Position)} of {data.ClosestAirport.ICAO} ({data.ClosestAirport.AirportName})";
            AllowButtons = SetButtons();
            TrackerTimeDateUTC = data.FlightSimDateTime.ToLongString();
        }

        private bool SetButtons()
        {
            return false;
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