using CommonServiceLocator;
using Duenna.WPF.Interfaces;
using Duenna.WPF.Services;
using Duenna.WPF.Trackers;
using EW.Duenna.Interfaces;
using EW.FlightSimulator.Common.Connector;
using EW.FlightSimulator.Common.Export;
using EW.FlightSimulator.Common.Interfaces;
using GalaSoft.MvvmLight.Ioc;
using GalaSoft.MvvmLight.Threading;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using Unity;

namespace Duenna.WPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private Mutex instanceMutex = null;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var uniqueName = string.Format("{0}_{1}_{2}", Environment.MachineName, Environment.UserName, Path.GetFileName(Assembly.GetEntryAssembly().GetName().Name));
            instanceMutex = new Mutex(true, uniqueName, out bool createdNew);
            if (!createdNew)
            {
                instanceMutex = null;
                MessageBox.Show("You may only run one instance of this application.", "FS-DUENNA", MessageBoxButton.OK, MessageBoxImage.Error);
                Current.Shutdown();
                return;
            }

            // Setup unhandled exception handlers
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            DispatcherHelper.UIDispatcher.UnhandledException += UIDispatcher_UnhandledException;

            WPF.Startup.Start(Environment.GetCommandLineArgs());

            ////var uc = new UnityContainer();
            ////ServiceLocator.SetLocatorProvider(() => new UnityServiceLocator(uc));


            //// Setup settings service and load settings
            //var settingsService = new SettingsService();
            //try
            //{
            //    settingsService.LoadSettings();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(string.Format("There was an error accessing the program settings. Settings will be reset.\r\n\r\nError : {0}", ex.Message), "FS Duenna Exception", MessageBoxButton.OK, MessageBoxImage.Error);
            //    settingsService.ResetSettings();
            //}

            //// setup logger
            //var logLocation = settingsService.Settings.FileOutputLocation;
            //try
            //{
            //    var logger = new DuennaLogger(logLocation) { Verbose = settingsService.Settings.VerboseLogging };
            //    SimpleIoc.Default.Register<ILogger>(() => logger);
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(string.Format("There was an error accessing the program log location.\r\n\r\nError : {0}", ex.Message), "FS Duenna Logger Exception", MessageBoxButton.OK, MessageBoxImage.Error);
            //    Current.Shutdown();
            //}

            //// setup sim connector
            //var sim = new FSUIPCConnector();

            //// check to see if exportdata argument added and if so attach the exporter
            //var args = Environment.GetCommandLineArgs();
            //if (args.Contains("exportdata", StringComparer.InvariantCultureIgnoreCase))
            //{
            //    MessageBox.Show("Export Data function has been activated.  This will generate a large csv file containing all the FSUIPC output, this file is only written on Duenna Exit, therefore the memory needed for Duenna will expand during use.  Please do not run Duenna in this mode for very long as it may cause performance degradation.  Thank you", "FS Duenna Export Data", MessageBoxButton.OK, MessageBoxImage.Exclamation);
            //    var export = new FSExport(logLocation);
            //    sim.AttachExporter(export);
            //}

            //var api = new FSDuennaSoftwareTracker();
            //var currentVersion = Assembly.GetExecutingAssembly().GetName(false).Version;

            //try
            //{
            //    var ver = api.CheckVersion();
            //    if (ver > currentVersion)
            //        MessageBox.Show($"A new version of FS Duenna has been released.\r\n\r\nCurrent Version : {currentVersion}\r\nNew Version : {ver}\r\n\r\nPlease visit http://fsduenna.software to update to the latest version", "FS Duenna", MessageBoxButton.OK, MessageBoxImage.Information);
            //}
            //catch (Exception)
            //{ }

            //// register default services
            //SimpleIoc.Default.Register<ISettingsService>(() => settingsService);
            //SimpleIoc.Default.Register(() => currentVersion);
            //SimpleIoc.Default.Register<IFlightSimConnector>(() => sim);
            //SimpleIoc.Default.Register<IMonitor, EW.Duenna.Monitor>();
            //SimpleIoc.Default.Register<FSDuennaComTracker>();
            //SimpleIoc.Default.Register<FSDuennaSoftwareTracker>(() => api);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            if (instanceMutex != null)
                instanceMutex.ReleaseMutex();

            base.OnExit(e);
        }

        private void UIDispatcher_UnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            var ex = e.Exception;

            GlobalExceptionShowException(ex);
            e.Handled = true;
            Current.Shutdown();
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var ex = e.ExceptionObject as Exception;

            GlobalExceptionShowException(ex);
            
            Current.Shutdown();
        }

        private void GlobalExceptionShowException(Exception ex)
        {
            try
            {
                var message = "An unhandled exception has occured:\r\n\r\nError Message : {0}";
                if (ex.InnerException != null)
                    message += "\r\nInner Exception : {1}";

                var logger = SimpleIoc.Default.GetInstance<ILogger>();
                logger.LogError(ex);

                MessageBox.Show(string.Format(message, ex.Message, ex.InnerException?.Message), "FS Duenna Unhandled Exception", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception) { }
        }


        static App()
        {
            // Start point for application
            DispatcherHelper.Initialize();
        }

    }
}
