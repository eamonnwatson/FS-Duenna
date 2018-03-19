using Duenna.WPF.Interfaces;
using Duenna.WPF.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Duenna.WPF.Design
{
    class DesignSettings : ISettingsService
    {
        public SettingsModal Settings { get; }

        public DesignSettings()
        {
            Settings = new SettingsModal();
        }

        public void LoadSettings()
        {
        }

        public void SaveSettings()
        {
        }
    }
}
