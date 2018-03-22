using Duenna.WPF.Interfaces;
using GalaSoft.MvvmLight.CommandWpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public RelayCommand SettingsCommand { get; internal set; }
        public RelayCommand SettingsOKCommand { get; internal set; }
        public RelayCommand SettingsCancelCommand { get; internal set; }
        public RelayCommand SettingsOutputFolderCommand { get; internal set; }
        public RelayCommand SettingsCreateNewUserCommand { get; internal set; }
        public RelayCommand SettingsCreateNewTeamCommand { get; internal set; }
        public RelayCommand SettingsCreateNewEventCommand { get; internal set; }

    }
}
