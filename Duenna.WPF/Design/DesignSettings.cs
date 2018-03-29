using Duenna.WPF.Interfaces;
using Duenna.WPF.Model;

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
