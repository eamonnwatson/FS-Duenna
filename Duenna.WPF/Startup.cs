using CommonServiceLocator;
using Duenna.WPF.Design;
using Duenna.WPF.Interfaces;
using Duenna.WPF.Model;
using Duenna.WPF.Services;
using Duenna.WPF.Trackers;
using Duenna.WPF.ViewModel;
using EW.Duenna;
using EW.Duenna.Builders;
using EW.Duenna.Interfaces;
using EW.Duenna.Map;
using EW.FlightSimulator.AirportFinder;
using EW.FlightSimulator.Common.Connector;
using EW.FlightSimulator.Common.Export;
using EW.FlightSimulator.Common.Interfaces;
using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Unity;
using Unity.Injection;

namespace Duenna.WPF
{
    static class Startup
    {
        public static void Start(string[] args)
        {

            var uc = new UnityContainer();
            var sim = new FSUIPCConnector();

            var settings = CreateSettingService();
            var logger = CreateLoggingService(settings.Settings);

            var map = MapBoxBuilder
                .CreateBuilder(Encoding.ASCII.GetString(Secret.MapBoxKey.ToArray()));

            var monitorConfig = new MonitorConfiguration()
            {
                FlightSim = sim,
                AirportFinder = new AirportFinder(),
                ApplicationVersion = Assembly.GetExecutingAssembly().GetName(false).Version,
                TextBuilder = TextBuilder.CreateBuilder(),
                ImageBuilder = ImageBuilder.CreateBuilder(map)
            };
            
            CheckForExport(args, sim, settings.Settings);
            CheckForNewVersion();


            //Container Setup
            uc.RegisterInstance<ILogger>(logger);
            uc.RegisterInstance<ISettingsService>(settings);
            uc.RegisterInstance<IFlightSimConnector>(sim);
            uc.RegisterInstance<MonitorConfiguration>(monitorConfig);
            uc.RegisterType<IMonitor, Monitor>();
            uc.RegisterType<FSDuennaComTracker>();

            //WPF needed services
            uc.RegisterType<IWindowFactory, WindowFactory>();
            uc.RegisterType<IWindowManager, WindowManager>();
            uc.RegisterType<IDialogService, DialogService>();
            uc.RegisterType<IOService, FileDialogService>();

            // Setup ViewModels
            uc.RegisterType<MainViewModel>();
            uc.RegisterType<AboutViewModel>();
            uc.RegisterType<ReviewViewModel>();
            uc.RegisterType<SettingsViewModel>();
            
            ServiceLocator.SetLocatorProvider(() => new UnityServiceLocator(uc));
        }

        private static void CheckForNewVersion()
        {
            var api = new FSDuennaSoftwareTracker();
            var currentVersion = Assembly.GetExecutingAssembly().GetName(false).Version;

            try
            {
                var ver = api.CheckVersion();
                if (ver > currentVersion)
                    MessageBox.Show($"A new version of FS Duenna has been released.\r\n\r\nCurrent Version : {currentVersion}\r\nNew Version : {ver}\r\n\r\nPlease visit http://fsduenna.software to update to the latest version", "FS Duenna", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception)
            { }

        }

        private static void CheckForExport(string[] args, FSUIPCConnector sim, SettingsModal settings)
        {
            if (args.Contains("exportdata", StringComparer.InvariantCultureIgnoreCase))
            {
                MessageBox.Show("Export Data function has been activated.  This will generate a large csv file containing all the FSUIPC output, this file is only written on Duenna Exit, therefore the memory needed for Duenna will expand during use.  Please do not run Duenna in this mode for very long as it may cause performance degradation.  Thank you", "FS Duenna Export Data", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                var export = new FSExport(settings.FileOutputLocation);
                sim.AttachExporter(export);
            }
        }

        private static ILogger CreateLoggingService(SettingsModal settings)
        {
            try
            {
                var logger = new DuennaLogger(settings.FileOutputLocation) { Verbose = settings.VerboseLogging };
                return logger;
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("There was an error accessing the program log location.\r\n\r\nError : {0}", ex.Message), "FS Duenna Logger Exception", MessageBoxButton.OK, MessageBoxImage.Error);
                throw;
            }
        }

        private static SettingsService CreateSettingService()
        {
            var settings = new SettingsService();

            try
            {
                settings.LoadSettings();
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("There was an error accessing the program settings. Settings will be reset.\r\n\r\nError : {0}", ex.Message), "FS Duenna Exception", MessageBoxButton.OK, MessageBoxImage.Error);
                settings.ResetSettings();
            }

            return settings;
        }
    }
}
