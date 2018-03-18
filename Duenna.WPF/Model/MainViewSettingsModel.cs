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

        public bool DisplaySettingsPanel
        {
            get { return displaySettingsPanel; }
            set { Set(ref displaySettingsPanel, value); }
        }

        public MainViewSettingsModel()
        {
            DisplaySettingsPanel = false;
        }
    }
}
