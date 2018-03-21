using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace Duenna.WPF.Model
{
    public class MainViewSettingsModel : ObservableObject
    {
        private bool displaySettingsPanel;
        private bool checkboxConnectAutomatically;
        private bool checkboxVerboseMode;
        private string textOutputLocation;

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
        public SecureString TextPassword { get; set; }

        public MainViewSettingsModel()
        {
            DisplaySettingsPanel = true;
        }
    }
}
