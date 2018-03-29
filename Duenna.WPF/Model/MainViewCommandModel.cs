using Duenna.WPF.Interfaces;
using GalaSoft.MvvmLight.CommandWpf;

namespace Duenna.WPF.Model
{
    public class MainViewCommandModel
    {
        public RelayCommand<ICloseable> CloseCommand { get; internal set; }
        public RelayCommand ConnectCommand { get; internal set; }
        public RelayCommand<bool> AutoBatonCommand { get; internal set; }
        public RelayCommand<bool> AutopilotCommand { get; internal set; }
        public RelayCommand<bool> BatonWingmanCommand { get; internal set; }
        public RelayCommand TopUpFuelCommand { get; internal set; }
        public RelayCommand SyncDateTimeCommand { get; internal set; }
        public RelayCommand AboutCommand { get; internal set; }
        public RelayCommand TakeCommand { get; internal set; }
        public RelayCommand DropCommand { get; internal set; }
        public RelayCommand ResetCommand { get; internal set; }
        public RelayCommand FlightLinkCommand { get; internal set; }

        public RelayCommand SettingsCommand { get; internal set; }
        
    }
}
