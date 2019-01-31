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
    /// <summary>
    /// Startup class, sets up all initial objects.
    /// </summary>
    static class Startup
    {
        /// <summary>
        /// Creates IOC Container, sets up all initial objects for Duenna.
        /// </summary>
        /// <param name="args">Command Line arguments</param>
        public static void Start(string[] args)
        {

            var uc = new UnityContainer();
            var sim = new FSUIPCConnector();
            var ver = new FSDuennaSoftwareTracker();

            var settings = CreateSettingService();
            var logger = CreateLoggingService(settings.Settings);

            // Secret file which is not included in Repo..
            ISecret secret = new Secret();

            var map = MapBoxBuilder
                .CreateBuilder(Encoding.ASCII.GetString(secret.MapBoxKey.ToArray()));

            var monitorConfig = new MonitorConfiguration()
            {
                FlightSim = sim,
                AirportFinder = new AirportFinder(),
                ApplicationVersion = Assembly.GetExecutingAssembly().GetName(false).Version,
                TextBuilder = TextBuilder.CreateBuilder(),
                ImageBuilder = ImageBuilder.CreateBuilder(map)
            };
            
            CheckForExport(args, sim, settings.Settings);
            CheckForNewVersion(ver);


            //Container Setup
            uc.RegisterInstance<ILogger>(logger);
            uc.RegisterInstance<ISettingsService>(settings);
            uc.RegisterInstance<IFlightSimConnector>(sim);
            uc.RegisterInstance<IVersionChecker>(ver);
            uc.RegisterInstance<MonitorConfiguration>(monitorConfig);
            uc.RegisterInstance<FSDuennaSoftwareTracker>(ver);
            uc.RegisterInstance<FSDuennaComTracker>(new FSDuennaComTracker());
            uc.RegisterType<IMonitor, Monitor>();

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

        /// <summary>
        /// Will check to see if there is a new version of the software and display a message to user if there is.
        /// </summary>
        /// <param name="versionChecker">The Version Checker service to use</param>
        private static void CheckForNewVersion(IVersionChecker versionChecker)
        {
            var currentVersion = Assembly.GetExecutingAssembly().GetName(false).Version;

            try
            {
                var ver = versionChecker.CheckVersion();
                if (ver > currentVersion)
                    MessageBox.Show($"A new version of FS Duenna has been released.\r\n\r\nCurrent Version : {currentVersion}\r\nNew Version : {ver}\r\n\r\nPlease visit http://fsduenna.software to update to the latest version", "FS Duenna", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception)
            { }

        }

        /// <summary>
        /// Checks to see if user put exportdata as an argument in the command line and will attach a csv exporter to the simulator connector to output the raw data.
        /// </summary>
        /// <param name="args">Command Line Arguments</param>
        /// <param name="sim">Simulator connector object</param>
        /// <param name="settings">Settings entity</param>
        private static void CheckForExport(string[] args, FSUIPCConnector sim, SettingsModal settings)
        {
            if (args.Contains("exportdata", StringComparer.InvariantCultureIgnoreCase))
            {
                MessageBox.Show("Export Data function has been activated.  This will generate a large csv file containing all the FSUIPC output, this file is only written on Duenna Exit, therefore the memory needed for Duenna will expand during use.  Please do not run Duenna in this mode for very long as it may cause performance degradation.  Thank you", "FS Duenna Export Data", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                var export = new FSExport(settings.FileOutputLocation);
                sim.AttachExporter(export);
            }
        }

        /// <summary>
        /// Creates the logger service used for Duenna logging.
        /// </summary>
        /// <param name="settings">The Duenna Settings entity</param>
        /// <returns>Logger Service object</returns>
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

        /// <summary>
        /// Creates Settings Service and loads all the program settings from the settings file.  If an error is encountered 
        /// reading the file the settings will be set to default values.
        /// </summary>
        /// <returns>Settings Service object</returns>
        private static ISettingsService CreateSettingService()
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
