using Duenna.WPF.Interfaces;
using Duenna.WPF.Trackers;
using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.CommandWpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Duenna.WPF.ViewModel
{
    public class NewItemViewModel : ViewModelBase
    {
        public RelayCommand<ICloseable> CloseCommand { get; private set; }
        public RelayCommand<ICloseable> OKCommand { get; private set; }

        private string textTitle;
        private string textUsername;
        private string textEmail;
        private string textNewEvent;
        private string textNewTeam;
        private bool enabledSaveCancelButtons;
        private bool displayNewUser;
        private bool displayNewEvent;
        private bool displayNewTeam;

        public string TextTitle
        {
            get { return textTitle; }
            set { Set(ref textTitle, value); }
        }
        public string TextUsername
        {
            get { return textUsername; }
            set { Set(ref textUsername, value); }
        }
        public string TextEmail
        {
            get { return textEmail; }
            set { Set(ref textEmail, value); }
        }
        public string TextNewEvent
        {
            get { return textNewEvent; }
            set { Set(ref textNewEvent, value); }
        }
        public string TextNewTeam
        {
            get { return textNewTeam; }
            set { Set(ref textNewTeam, value); }
        }
        public bool EnabledSaveCancelButtons
        {
            get { return enabledSaveCancelButtons; }
            set { Set(ref enabledSaveCancelButtons, value); }
        }
        public bool DisplayNewUser
        {
            get { return displayNewUser; }
            set { Set(ref displayNewUser, value); }
        }
        public bool DisplayNewEvent
        {
            get { return displayNewEvent; }
            set { Set(ref displayNewEvent, value); }
        }
        public bool DisplayNewTeam
        {
            get { return displayNewTeam; }
            set { Set(ref displayNewTeam, value); }
        }

        public string Password { get; set; }

        private readonly ISettingsService settingsService;
        private readonly IDialogService dialog;
        private readonly FSDuennaComTracker fsDuennaComTracker;


        public NewItemViewModel(ISettingsService settings,
                                 IDialogService ds,
                                 FSDuennaComTracker tracker)
        {
            settingsService = settings;
            fsDuennaComTracker = tracker;
            dialog = ds;
            
            CloseCommand = new RelayCommand<ICloseable>(window => window.Close());
            OKCommand = new RelayCommand<ICloseable>(SaveSettings);

            EnabledSaveCancelButtons = true;
        }

        private async void SaveSettings(ICloseable window)
        {
            EnabledSaveCancelButtons = false;
            bool result = false;

            if (DisplayNewUser)
                result = await SaveNewUser();
            else if (DisplayNewTeam)
                result = SaveNewTeam();
            else if (DisplayNewEvent)
                result = await SaveNewEvent();

            if (result)
                window.Close();

            EnabledSaveCancelButtons = true;
        }

        private async Task<bool> SaveNewEvent()
        {
            var errorOutput = new List<string>();
            if (string.IsNullOrWhiteSpace(TextNewEvent))
                errorOutput.Add("Please enter an event name");

            if (errorOutput.Count > 0)
            {
                dialog.ShowError("You have not entered all the necessary data.\r\n\r\nErrors:\r\n" + string.Join(Environment.NewLine, errorOutput.ToArray()), "FS Duenna");
                return false;
            }

            var newEvent = await fsDuennaComTracker.CreateEvent(TextNewEvent, false);

            settingsService.Settings.TrackingEventHash = newEvent.Hash;
            settingsService.Settings.TrackingEventName = newEvent.Name;

            return true;
        }

        private bool SaveNewTeam()
        {
            var errorOutput = new List<string>();
            if (string.IsNullOrWhiteSpace(TextNewTeam))
                errorOutput.Add("Please enter a team name");

            if (errorOutput.Count > 0)
            {
                dialog.ShowError("You have not entered all the necessary data.\r\n\r\nErrors:\r\n" + string.Join(Environment.NewLine, errorOutput.ToArray()), "FS Duenna");
                return false;
            }

            settingsService.Settings.TrackingTeam = TextNewTeam;
            fsDuennaComTracker.TeamName = TextNewTeam;

            dialog.ShowMessage("This team will be created with your account as the administrator as soon as you record your first flight", "FS Duenna", Services.DialogButton.OK, Services.DialogIcon.Information);

            return true;
        }

        private async Task<bool> SaveNewUser()
        {
            var errorOutput = new List<string>();
            if (string.IsNullOrWhiteSpace(TextUsername))
                errorOutput.Add("Please enter a username");
            if (string.IsNullOrWhiteSpace(Password))
                errorOutput.Add("Please enter a password");
            if (string.IsNullOrWhiteSpace(TextEmail))
                errorOutput.Add("Please enter an email address");

            if (errorOutput.Count > 0)
            {
                dialog.ShowError("You have not entered all the necessary data.\r\n\r\nErrors:\r\n" + string.Join(Environment.NewLine, errorOutput.ToArray()), "FS Duenna");
                return false;
            }

            await fsDuennaComTracker.CreateUser(TextUsername, Password, TextEmail);

            settingsService.Settings.TrackingUsername = TextUsername;
            settingsService.Settings.TrackingPassword = Password;

            return true;
        }
    }
}
