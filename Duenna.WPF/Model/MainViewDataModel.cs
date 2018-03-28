using EW.Duenna.Enums;
using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Duenna.WPF.Model
{
    public class MainViewDataModel : ObservableObject
    {
        private string textVersion;
        private string textStatus;
        private string textSubStatus;
        private string textTrackerLocation;
        private string textTrackerAirportLocation;
        private string textTrackerAircraft;
        private string textTrackerMaxValues;
        private string textTrackerOverspeed;
        private string textTrackerInverted;
        private string textTrackerTimeDateUTC;
        private string textTrackerBaton;
        private string textTrackerNumBatonErrors;
        private string textTrackerBatonErrorDescription;
        private string textStatusBarConnection;
        private string textStatusBarFlightsim;
        private string textErrorMessage;
        private string textDuennaTooltipMessage;

        private string commandTextAutoBaton;
        private string commandTextBatonWingman;
        private string commandTextAutopilot;

        private bool displayFlightLinkButton;
        private bool displayNavButtons;
        private bool displayConnectButton;
        private bool displayTakeButton;
        private bool displayResetButton;
        private bool displayDropButton;
        private bool displaySubStatus;
        private bool displayErrorMessage;
        private bool displaySettingsButton;

        private bool styleTrackerErrorMessage;
        private FlightStatus styleFlightStatus;

        private bool checkedAutoBaton;
        private bool checkedAutopilot;
        private bool checkedBatonWingman;

        private bool enabledAutoBaton;
        private bool enabledAutopilot;
        private bool enabledBatonWingman;

        /// <summary>
        /// Main Window Title
        /// </summary>
        public string TextVersion
        {
            get { return textVersion; }
            set { Set(ref textVersion, value); }
        }
        /// <summary>
        /// Large Status message in center window
        /// </summary>
        public string TextStatus
        {
            get { return textStatus; }
            set { Set(ref textStatus, value); }
        }
        /// <summary>
        /// Small sub status message in center window (must not exceed one line)
        /// </summary>
        public string TextSubStatus
        {
            get { return textSubStatus; }
            set { Set(ref textSubStatus, value); DisplaySubStatus = !string.IsNullOrWhiteSpace(value); }
        }
        /// <summary>
        /// Airplanes current Location
        /// </summary>
        public string TextTrackerLocation
        {
            get { return textTrackerLocation; }
            set { Set(ref textTrackerLocation, value); }
        }
        /// <summary>
        /// Closest Airport or Airport taken off from
        /// </summary>
        public string TextTrackerAirportLocation
        {
            get { return textTrackerAirportLocation; }
            set { Set(ref textTrackerAirportLocation, value); }
        }
        /// <summary>
        /// Current Aircraft
        /// </summary>
        public string TextTrackerAircraft
        {
            get { return textTrackerAircraft; }
            set { Set(ref textTrackerAircraft, value); }
        }
        /// <summary>
        /// Maximum values (ie, Altitude / GS / TAS / Mach)
        /// </summary>
        public string TextTrackerMaxValues
        {
            get { return textTrackerMaxValues; }
            set { Set(ref textTrackerMaxValues, value); }
        }
        /// <summary>
        /// Number of Overspeed occurances and time in OS
        /// </summary>
        public string TextTrackerOverspeed
        {
            get { return textTrackerOverspeed; }
            set { Set(ref textTrackerOverspeed, value); }
        }
        /// <summary>
        /// Number of Inverted occurances and time spent inverted.
        /// </summary>
        public string TextTrackerInverted
        {
            get { return textTrackerInverted; }
            set { Set(ref textTrackerInverted, value); }
        }
        /// <summary>
        /// Current Date / Time UTC (Flightsim)
        /// </summary>
        public string TextTrackerTimeDateUTC
        {
            get { return textTrackerTimeDateUTC; }
            set { Set(ref textTrackerTimeDateUTC, value); }
        }
        /// <summary>
        /// Current Baton Status information
        /// </summary>
        public string TextTrackerBaton
        {
            get { return textTrackerBaton; }
            set { Set(ref textTrackerBaton, value); }
        }
        /// <summary>
        /// Number of Baton Errors
        /// </summary>
        public string TextTrackerNumBatonErrors
        {
            get { return textTrackerNumBatonErrors; }
            set { Set(ref textTrackerNumBatonErrors, value); }
        }
        /// <summary>
        /// Last Baton Error Description
        /// </summary>
        public string TextTrackerBatonErrorDescription
        {
            get { return textTrackerBatonErrorDescription; }
            set { Set(ref textTrackerBatonErrorDescription, value); }
        }
        /// <summary>
        /// Current connection status to FSUIPC
        /// </summary>
        public string TextStatusBarConnection
        {
            get { return textStatusBarConnection; }
            set { Set(ref textStatusBarConnection, value); }
        }
        /// <summary>
        /// Flight simulator currently connected to
        /// </summary>
        public string TextStatusBarFlightsim
        {
            get { return textStatusBarFlightsim; }
            set { Set(ref textStatusBarFlightsim, value); }
        }
        /// <summary>
        /// Large Error Message (only shown if error connecting to Flight Simulator)
        /// </summary>
        public string TextErrorMessage
        {
            get { return textErrorMessage; }
            set { Set(ref textErrorMessage, value); }
        }
        /// <summary>
        /// Status message tooltip (shows failures)
        /// </summary>
        public string TextDuennaTooltipMessage
        {
            get { return textDuennaTooltipMessage; }
            set { Set(ref textDuennaTooltipMessage, value); }
        }

        /// <summary>
        /// Auto Baton Button Text
        /// </summary>
        public string CommandTextAutoBaton
        {
            get { return commandTextAutoBaton; }
            set { Set(ref commandTextAutoBaton, value); }
        }
        /// <summary>
        /// Baton Wingman Button Text
        /// </summary>
        public string CommandTextBatonWingman
        {
            get { return commandTextBatonWingman; }
            set { Set(ref commandTextBatonWingman, value); }
        }
        /// <summary>
        /// Autopilot Button Text
        /// </summary>
        public string CommandTextAutopilot
        {
            get { return commandTextAutopilot; }
            set { Set(ref commandTextAutopilot, value); }
        }

        public bool DisplayFlightLinkButton
        {
            get { return displayFlightLinkButton; }
            set { Set(ref displayFlightLinkButton, value); }
        }
        public bool DisplayNavButtons
        {
            get { return displayNavButtons; }
            set { Set(ref displayNavButtons, value); }
        }
        public bool DisplayConnectButton
        {
            get { return displayConnectButton; }
            set { Set(ref displayConnectButton, value); }
        }
        public bool DisplayTakeButton
        {
            get { return displayTakeButton; }
            set { Set(ref displayTakeButton, value); }
        }
        public bool DisplayResetButton
        {
            get { return displayResetButton; }
            set { Set(ref displayResetButton, value); }
        }
        public bool DisplayDropButton
        {
            get { return displayDropButton; }
            set { Set(ref displayDropButton, value); }
        }
        public bool DisplaySubStatus
        {
            get { return displaySubStatus; }
            set { Set(ref displaySubStatus, value); }
        }
        public bool DisplayErrorMessage
        {
            get { return displayErrorMessage; }
            set { Set(ref displayErrorMessage, value); }
        }
        public bool DisplaySettingsButton
        {
            get { return displaySettingsButton; }
            set { Set(ref displaySettingsButton, value); }
        }

        public bool StyleTrackerErrorMessage
        {
            get { return styleTrackerErrorMessage; }
            set { Set(ref styleTrackerErrorMessage, value); }
        }
        public FlightStatus StyleFlightStatus
        {
            get { return styleFlightStatus; }
            set { Set(ref styleFlightStatus, value); }
        }

        public bool CheckedAutoBaton
        {
            get { return checkedAutoBaton; }
            set { CommandTextAutoBaton = value ? "ENABLED" : "DISABLED"; Set(ref checkedAutoBaton, value); }
        }
        public bool CheckedAutoPilot
        {
            get { return checkedAutopilot; }
            set { CommandTextAutopilot = value ? "ENABLED" : "DISABLED"; Set(ref checkedAutopilot, value); }
        }
        public bool CheckedBatonWingman
        {
            get { return checkedBatonWingman; }
            set { CommandTextBatonWingman = value ? "ENABLED" : "DISABLED"; Set(ref checkedBatonWingman, value); }
        }

        public bool EnabledAutoBaton
        {
            get { return enabledAutoBaton; }
            set { Set(ref enabledAutoBaton, value); }
        }
        public bool EnabledAutoPilot
        {
            get { return enabledAutopilot; }
            set { Set(ref enabledAutopilot, value); }
        }
        public bool EnabledBatonWingman
        {
            get { return enabledBatonWingman; }
            set { Set(ref enabledBatonWingman, value); }
        }

        public MainViewDataModel()
        {
            TextVersion = "FS Duenna";
            TextStatus = "NOT CONNECTED";
            TextSubStatus = string.Empty;
            TextStatusBarConnection = "NOT CONNECTED";
            TextStatusBarFlightsim = "NONE";

            CommandTextAutoBaton = "DISABLED";
            CommandTextBatonWingman = "DISABLED";
            CommandTextAutopilot = "DISABLED";

            DisplayFlightLinkButton = false;
            DisplayNavButtons = false;
            DisplayConnectButton = false;
            DisplayTakeButton = false;
            DisplayResetButton = false;
            DisplayDropButton = false;
            DisplaySubStatus = false;
            DisplayErrorMessage = false;
            DisplaySettingsButton = false;

            StyleTrackerErrorMessage = false;
            StyleFlightStatus = FlightStatus.INVALID;

            CheckedAutoBaton = false;
            CheckedAutoPilot = false;

            EnabledAutoBaton = false;
            EnabledAutoPilot = false;

            ResetData();
        }

        public void ResetData()
        {
            TextTrackerAircraft = "NO ACTIVE FLIGHT";
            TextTrackerAirportLocation = "NO ACTIVE FLIGHT";
            TextTrackerBaton = "NO ACTIVE FLIGHT";
            TextTrackerInverted = "NO ACTIVE FLIGHT";
            TextTrackerLocation = "NO ACTIVE FLIGHT";
            TextTrackerMaxValues = "NO ACTIVE FLIGHT";
            TextTrackerOverspeed = "NO ACTIVE FLIGHT";
            TextTrackerTimeDateUTC = "NO ACTIVE FLIGHT";
            TextTrackerNumBatonErrors = "NO ERRORS";
            TextTrackerBatonErrorDescription = string.Empty;
            TextErrorMessage = string.Empty;
            TextDuennaTooltipMessage = string.Empty;

            DisplayFlightLinkButton = false;
        }

    }
}
