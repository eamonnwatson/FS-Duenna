using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using static Duenna.WPF.Trackers.FSDuennaComTracker;

namespace Duenna.WPF.Model
{
    public class MainViewSettingsModel : ObservableObject
    {
        private bool displaySettingsNewUserPanel;
        private bool displaySettingsNewEventPanel;
        private bool displaySettingsNewTeamPanel;
        private bool displaySettingsPanel;
        private bool checkboxConnectAutomatically;
        private bool checkboxVerboseMode;
        private string textOutputLocation;

        public bool DisplaySettingsNewUserPanel
        {
            get { return displaySettingsNewUserPanel; }
            set { Set(ref displaySettingsNewUserPanel, value); }
        }
        public bool DisplaySettingsNewEventPanel
        {
            get { return displaySettingsNewEventPanel; }
            set { Set(ref displaySettingsNewEventPanel, value); }
        }
        public bool DisplaySettingsNewTeamPanel
        {
            get { return displaySettingsNewTeamPanel; }
            set { Set(ref displaySettingsNewTeamPanel, value); }
        }
        public bool DisplaySettingsPanel
        {
            get { return displaySettingsPanel; }
            set { Set(ref displaySettingsPanel, value); }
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
        public string TextOutputLocation
        {
            get { return textOutputLocation; }
            set { Set(ref textOutputLocation, value); }
        }

        private bool checkboxEnableTracking;
        private bool checkboxPrivateTracking;
        private string textUsername;
        private string textSelectedTeam;
        private DuennaEvent selectedEvent;
        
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
        public ObservableCollection<DuennaEvent> DuennaEvents { get; private set; }
        public ObservableCollection<string> DuennaTeams { get; private set; }

        public bool DuennaError { get; set; }

        public MainViewSettingsModel()
        {
            DisplaySettingsPanel = false;
            DuennaEvents = new ObservableCollection<DuennaEvent>();
            DuennaTeams = new ObservableCollection<string>();
        }
    }
}
