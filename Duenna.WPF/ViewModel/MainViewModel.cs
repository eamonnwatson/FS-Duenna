using Duenna.WPF.Interfaces;
using Duenna.WPF.Services;
using EW.Duenna.Interfaces;
using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.CommandWpf;
using System.Reflection;
using System;
using EW.Duenna;

namespace Duenna.WPF.ViewModel
{
    /// <summary>
    /// This class contains properties that the main View can data bind to.
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private const string DIALOG_CAPTION = "FS Duenna";
        private const string CLOSE_DIALOG_TEXT = "Closing Application\r\n\r\nAre you sure you wish to terminate the application?";


        private readonly IMonitor monitor;
        private readonly IDialogService dialog;

        private string version;
        public string DisplayVersion
        {
            get { return version; }
            set { Set(ref version, value); }
        }

        public RelayCommand<ICloseable> CloseCommand { get; private set; }

        /// <summary>
        /// Initializes a new instance of the MainViewModel class.
        /// </summary>
        public MainViewModel(IMonitor inMonitor, IDialogService ds)
        {
            monitor = inMonitor;
            dialog = ds;

            VMSetup();
        }

        public override void Cleanup()
        {
            // Clean up if needed

            base.Cleanup();
        }

        private void VMSetup()
        {
            monitor.DataReceived += Monitor_DataReceived;
            monitor.ValidationReceived += Monitor_ValidationReceived;

            var ver = Assembly.GetExecutingAssembly().GetName(false).Version;
            DisplayVersion = $"FS Duenna V{ver.Major}";

            CloseCommand = new RelayCommand<ICloseable>(CloseWindow);
        }

        private void Monitor_ValidationReceived(object sender, ValidationEventArgs e)
        {
        }

        private void Monitor_DataReceived(object sender, MonitorEventArgs e)
        {
            
        }

        private void CloseWindow(ICloseable window)
        {
            if (window != null)
            {
                var result = dialog.ShowMessage(CLOSE_DIALOG_TEXT, DIALOG_CAPTION, DialogButton.YesNo, DialogIcon.Exclamation);
                if (result == DialogResult.Yes)
                {
                    window.Close();
                }
            }
            
        }

    }
}