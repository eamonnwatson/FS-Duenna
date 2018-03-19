using Duenna.WPF.Model;

namespace Duenna.WPF.Interfaces
{
    public interface ISettingsService
    {
        SettingsModal Settings { get; }

        void LoadSettings();
        void SaveSettings();
    }
}