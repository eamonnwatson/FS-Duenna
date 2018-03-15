using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Duenna.WPF.Design;
using Duenna.WPF.Services;
using EW.Duenna.Interfaces;
using EW.FlightSimulator.Common.Connector;
using EW.FlightSimulator.Common.Interfaces;
using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Ioc;
using GalaSoft.MvvmLight.Threading;
using System.Reflection;

namespace Duenna.WPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        static App()
        {
            DispatcherHelper.Initialize();

            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            DispatcherHelper.UIDispatcher.UnhandledException += UIDispatcher_UnhandledException;

            var logLocation = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "FS-Duenna");

            try
            {
                var logger = new DuennaLogger(logLocation) { Verbose = true };
                SimpleIoc.Default.Register<ILogger>(() => logger);
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format("There was an error accessing the program log location.\r\n\r\nError : {0}", ex.Message), "FS Duenna Logger Exception", MessageBoxButton.OK, MessageBoxImage.Error);
                Current.Shutdown();
            }

            if (ViewModelBase.IsInDesignModeStatic)
            {
                if (!SimpleIoc.Default.IsRegistered<IMonitor>())
                    SimpleIoc.Default.Register<IMonitor, DesignMonitor>();
            }
            else
            {
                SimpleIoc.Default.Register(() => Assembly.GetExecutingAssembly().GetName(false).Version);
                SimpleIoc.Default.Register<IFlightSimConnector>(() => new FSUIPCConnector());
                SimpleIoc.Default.Register<IMonitor, EW.Duenna.Monitor>();
            }
        }

        private static void UIDispatcher_UnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            var ex = e.Exception;

            GlobalExceptionShowException(ex);

            Current.Shutdown();
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var ex = e.ExceptionObject as Exception;

            GlobalExceptionShowException(ex);

            Current.Shutdown();
        }

        private static void GlobalExceptionShowException(Exception ex)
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
    }
}
