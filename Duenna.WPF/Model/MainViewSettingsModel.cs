using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Duenna.WPF.Model
{
    public class MainViewSettingsModel : ObservableObject
    {
        private bool displaySettingsPanel;
        private bool checkboxConnectAutomatically;
        private bool checkboxVerboseMode;
        private string textFSINILocation;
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
        public string TextFSINILocation
        {
            get { return textFSINILocation; }
            set { Set(ref textFSINILocation, value); }
        }
        public string TextOutputLocation
        {
            get { return textOutputLocation; }
            set { Set(ref textOutputLocation, value); }
        }

        public MainViewSettingsModel()
        {
            DisplaySettingsPanel = false;
        }
    }
}
