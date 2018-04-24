using CommonServiceLocator;
using Duenna.WPF.Interfaces;
using Duenna.WPF.Model;
using Duenna.WPF.Services;
using Duenna.WPF.Trackers;
using EW.Duenna;
using EW.FlightSimulator.Common;
using EW.FlightSimulator.Common.Interfaces;
using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.CommandWpf;
using GalaSoft.MvvmLight.Messaging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using static Duenna.WPF.Trackers.FSDuennaComTracker;

namespace Duenna.WPF.ViewModel
{
    public class SettingsViewModel : ViewModelBase
    {
        private enum NewItem
        {
            NewUser,
            NewEvent,
            NewTeam
        }
        private const string FOLDER_UNABLE_READ = "Unable to read folder {0}, please select a new folder";

        public RelayCommand<ICloseable> CloseCommand { get; private set; }
        public RelayCommand<ICloseable> OKCommand { get; private set; }
        public RelayCommand OutputFolderCommand { get; private set; }
        public RelayCommand CreateNewUserCommand { get; private set; }
        public RelayCommand CreateNewTeamCommand { get; private set; }
        public RelayCommand CreateNewEventCommand { get; private set; }
        public ObservableCollection<DuennaEvent> DuennaEvents { get; private set; }
        public ObservableCollection<string> DuennaTeams { get; private set; }

        private bool enabledOnlineSettings;
        private bool enabledSaveCancelButtons;
        private bool checkboxConnectAutomatically;
        private bool checkboxVerboseMode;
        private bool checkboxEnableTracking;
        private bool checkboxPrivateTracking;
        private string textOutputLocation;
        private string textUsername;
        private string textSelectedTeam;
        private DuennaEvent selectedEvent;

        public bool EnabledOnlineSettings
        {
            get { return enabledOnlineSettings; }
            set { Set(ref enabledOnlineSettings, value); }
        }
        public bool EnabledSaveCancelButtons
        {
            get { return enabledSaveCancelButtons; }
            set { Set(ref enabledSaveCancelButtons, value); }
        }
        public bool CheckboxConnectAutomatically
        {
            get { return checkboxConnectAutomatically; }
            set { Set(ref checkboxConnectAutomatically, value); }
        }
        public bool CheckboxVerboseMode
        {
            get { return checkboxVerboseMode; }
            set { Set(ref checkboxVerboseMode, value); }
        }
        public bool CheckboxEnableTracking
        {
            get { return checkboxEnableTracking; }
            set { Set(ref checkboxEnableTracking, value); }
        }
        public bool CheckboxPrivateTracking
        {
            get { return checkboxPrivateTracking; }
            set { Set(ref checkboxPrivateTracking, value); }
        }
        public string TextOutputLocation
        {
            get { return textOutputLocation; }
            set { Set(ref textOutputLocation, value); }
        }
        public string TextUsername
        {
            get { return textUsername; }
            set { Set(ref textUsername, value); }
        }
        public string TextSelectedTeam
        {
            get { return textSelectedTeam; }
            set { Set(ref textSelectedTeam, value); }
        }
        public DuennaEvent SelectedEvent
        {
            get { return selectedEvent; }
            set { Set(ref selectedEvent, value); }
        }

        public string TextPassword { get; set; }
        
        private readonly ISettingsService settingsService;
        private readonly IOService ioService;
        private readonly IDialogService dialog;
        private readonly FSDuennaComTracker fsDuennaComTracker;
        private ILogger logger = NullLogger.Instance;

        public SettingsViewModel(ISettingsService settings, IDialogService ds, IOService io, FSDuennaComTracker tracker)
        {
            settingsService = settings;
            ioService = io;
            fsDuennaComTracker = tracker;
            dialog = ds;

            DuennaEvents = new ObservableCollection<DuennaEvent>();
            DuennaTeams = new ObservableCollection<string>();

            if (!IsInDesignMode)
                SetupVM();
        }

        public async void LoadSettings()
        {
            EnabledSaveCancelButtons = false;

            CheckboxConnectAutomatically = settingsService.Settings.ConnectAutomatically;
            CheckboxVerboseMode = settingsService.Settings.VerboseLogging;
            TextOutputLocation = settingsService.Settings.FileOutputLocation;
            CheckboxEnableTracking = settingsService.Settings.EnableFlightTracking;
            CheckboxPrivateTracking = settingsService.Settings.PrivateTracking;
            TextUsername = settingsService.Settings.TrackingUsername;
            TextPassword = settingsService.Settings.TrackingPassword;
            Messenger.Default.Send(new PasswordNotification() { Password = TextPassword });
            DuennaEvents.Clear();
            DuennaTeams.Clear();
            
            try
            {
                var events = await fsDuennaComTracker.GetEvents();
                var teams = await fsDuennaComTracker.GetTeams();

                foreach (var item in events)
                {
                    DuennaEvents.Add(item);
                }

                foreach (var item in teams)
                {
                    DuennaTeams.Add(item);
                }

                SelectedEvent = events.FirstOrDefault(a => a.Hash == settingsService.Settings.TrackingEventHash);
                TextSelectedTeam = settingsService.Settings.TrackingTeam;
                EnabledOnlineSettings = true;
            }
            catch (Exception ex)
            {
                EnabledOnlineSettings = false;
                DuennaEvents.Clear();
                DuennaTeams.Clear();
                DuennaEvents.Add(new DuennaEvent() { Name = "ERROR" });
                DuennaTeams.Add("ERROR");
                SelectedEvent = DuennaEvents[0];
                TextSelectedTeam = "ERROR";
                
                logger.LogError(ex);
                dialog.ShowError("There was an error getting the Duenna Teams / Events from fs-duenna.com. Those settings will not be saved.", "FS Duenna");
            }
            finally
            {
                EnabledSaveCancelButtons = true;
            }

        }

        private async void SaveSettings(ICloseable window)
        {
            EnabledSaveCancelButtons = false;
            var errorOutput = new List<string>();

            if (string.IsNullOrWhiteSpace(TextOutputLocation))
                errorOutput.Add("File Output Location cannot be blank");

            if (CheckboxEnableTracking && EnabledOnlineSettings)
            {
                if (string.IsNullOrWhiteSpace(TextUsername))
                    errorOutput.Add("Please enter a username");
                if (string.IsNullOrWhiteSpace(TextPassword))
                    errorOutput.Add("Please enter a password");
                if (SelectedEvent == null)
                    errorOutput.Add("Please Select an Event");
                if (string.IsNullOrWhiteSpace(TextSelectedTeam))
                    errorOutput.Add("Please Select a team");
            }

            if (errorOutput.Count > 0)
            {
                dialog.ShowError("There was an error saving your settings\r\n\r\nErrors:\r\n" + string.Join(Environment.NewLine, errorOutput.ToArray()), "FS Duenna");
                EnabledSaveCancelButtons = true;
                return;
            }

            if (!System.Extensions.CheckDirectoryAccess(TextOutputLocation))
            {
                dialog.ShowError(string.Format(FOLDER_UNABLE_READ, TextOutputLocation), "FS Duenna");
                EnabledSaveCancelButtons = true;
                return;
            }

            if (EnabledOnlineSettings)
            {
                var ver = Assembly.GetExecutingAssembly().GetName(false).Version;

                if (CheckboxEnableTracking)
                {
                    try
                    {
                        var check = await fsDuennaComTracker.ValidateSettings(TextUsername, TextPassword, SelectedEvent.Hash, ver);
                    }
                    catch (TrackingException ex)
                    {
                        logger.LogError(ex);
                        dialog.ShowError("There was an error validating.\r\n\r\nError : " + ex.Message, "FS Duenna");
                        EnabledSaveCancelButtons = true;
                        return;
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex);
                        dialog.ShowError("There was an error validating. Please try again later.", "FS Duenna");
                        EnabledSaveCancelButtons = true;
                        return;
                    }
                }

                settingsService.Settings.EnableFlightTracking = CheckboxEnableTracking;
                settingsService.Settings.PrivateTracking = CheckboxPrivateTracking;
                settingsService.Settings.TrackingUsername = TextUsername;
                settingsService.Settings.TrackingPassword = TextPassword;
                settingsService.Settings.TrackingTeam = TextSelectedTeam;

                fsDuennaComTracker.Username = TextUsername;
                fsDuennaComTracker.Password = TextPassword;
                fsDuennaComTracker.TrackingEnabled = CheckboxEnableTracking;
                fsDuennaComTracker.ServerPrivate = CheckboxPrivateTracking;
                fsDuennaComTracker.TeamName = TextSelectedTeam;
                fsDuennaComTracker.DuennaVersion = ver;

                if (SelectedEvent != null)
                {
                    settingsService.Settings.TrackingEventHash = SelectedEvent.Hash;
                    settingsService.Settings.TrackingEventName = SelectedEvent.Name;

                    fsDuennaComTracker.EventHash = SelectedEvent.Hash;
                    fsDuennaComTracker.EventName = SelectedEvent.Name;
                }

            }

            if (!settingsService.Settings.FileOutputLocation.Equals(TextOutputLocation, StringComparison.InvariantCultureIgnoreCase))
                dialog.ShowMessage("Output Location changes will take effect when applciation is restarted.", "FS Duenna", DialogButton.OK, DialogIcon.Information);

            settingsService.Settings.ConnectAutomatically = CheckboxConnectAutomatically;
            settingsService.Settings.VerboseLogging = CheckboxVerboseMode;
            settingsService.Settings.FileOutputLocation = TextOutputLocation;

            try
            {
                settingsService.SaveSettings();
                logger.Log("Settings Updated", true);
                logger.Verbose = CheckboxVerboseMode;
                window.Close();
            }
            catch (Exception ex)
            {
                dialog.ShowError($"There was an error saving \r\n\r\nError : {ex.Message}", "FS Duenna");
                EnabledSaveCancelButtons = true;
            }
        }
        
        private void SetupVM()
        {
            logger = ServiceLocator.Current.GetInstance<ILogger>();
            CloseCommand = new RelayCommand<ICloseable>(window => window.Close());
            OKCommand = new RelayCommand<ICloseable>(SaveSettings);
            OutputFolderCommand = new RelayCommand(SetupOutputFolder);
            CreateNewUserCommand = new RelayCommand(() => OpenNewItemWindow(NewItem.NewUser));
            CreateNewTeamCommand = new RelayCommand(() => OpenNewItemWindow(NewItem.NewTeam));
            CreateNewEventCommand = new RelayCommand(() => OpenNewItemWindow(NewItem.NewEvent));
            EnabledOnlineSettings = false;
        }

        private void OpenNewItemWindow(NewItem newItem)
        {
            var window = new NewItemView();
            var windowVM = new NewItemViewModel(settingsService, dialog, logger, fsDuennaComTracker);

            window.DataContext = windowVM;

            switch (newItem)
            {
                case NewItem.NewUser:
                    windowVM.DisplayNewUser = true;
                    windowVM.TextTitle = "Create New User";
                    break;
                case NewItem.NewEvent:
                    windowVM.DisplayNewEvent = true;
                    windowVM.TextTitle = "Create New Event";
                    break;
                case NewItem.NewTeam:
                default:
                    windowVM.DisplayNewTeam = true;
                    windowVM.TextTitle = "Create New Team";
                    break;
            }
            
            window.ShowActivated = true;
            var result = window.ShowDialog();

            if (result.HasValue && result.Value)
            {
                switch (newItem)
                {
                    case NewItem.NewUser:
                        TextUsername = fsDuennaComTracker.Username;
                        TextPassword = fsDuennaComTracker.Password;
                        Messenger.Default.Send(new PasswordNotification() { Password = TextPassword });

                        break;
                    case NewItem.NewEvent:
                        var newEvent = new DuennaEvent()
                        {
                            Name = fsDuennaComTracker.EventName,
                            Hash = fsDuennaComTracker.EventHash,
                        };

                        DuennaEvents.Add(newEvent);
                        SelectedEvent = newEvent;
                        break;
                    case NewItem.NewTeam:
                    default:
                        DuennaTeams.Add(fsDuennaComTracker.TeamName);
                        TextSelectedTeam = fsDuennaComTracker.TeamName;
                        break;
                }
            }
        }

        private void SetupOutputFolder()
        {
            var newfolder = ioService.ShowFolderBrowserWindow();

            if (!string.IsNullOrWhiteSpace(newfolder))
                TextOutputLocation = newfolder;
        }
    }
}
