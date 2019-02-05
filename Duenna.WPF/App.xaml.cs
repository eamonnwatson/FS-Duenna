using EW.FlightSimulator.Common.Interfaces;
using GalaSoft.MvvmLight.Ioc;
using GalaSoft.MvvmLight.Threading;
using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Threading;

namespace Duenna.WPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private Mutex instanceMutex = null;

        /// <summary>
        /// Start point for application
        /// </summary>
        static App()
        {
            DispatcherHelper.Initialize();
        }

        /// <summary>
        /// Constructor for our WPF application.
        /// </summary>
        public App()
        {
            Startup += App_Startup;
            Exit += App_Exit;
        }

        /// <summary>
        /// Application Startup Event Handler which is called when the application starts.
        /// Will setup and create initial objects
        /// </summary>
        /// <param name="sender">Application object</param>
        /// <param name="e">Startup Event Arguments</param>
        private void App_Startup(object sender, StartupEventArgs e)
        {
            var culture = new CultureInfo("en-US");
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            // Setup the object to prevent more then one instance from being loaded.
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
        }

        /// <summary>
        /// Application Exit Event Handler which is called when the application exits.
        /// Releases Mutex object to allow this application be run again.
        /// </summary>
        /// <param name="sender">Application object</param>
        /// <param name="e">Exit Event Arguments</param>
        private void App_Exit(object sender, ExitEventArgs e)
        {
            if (instanceMutex != null)
                instanceMutex.ReleaseMutex();
        }

        /// <summary>
        /// Dispatched Unhandled Exception Event handler which is called if an exception occures during Dispatched Invoke or BeginInvoke methods.
        /// Shows the exception to the user, logs it and closes application as the exception is unhandled as the state of the application is unknown.
        /// </summary>
        /// <param name="sender">Application object</param>
        /// <param name="e">Dispatched Unhandled Exception Event Arguments</param>
        private void UIDispatcher_UnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            var ex = e.Exception;

            GlobalExceptionShowException(ex);
            e.Handled = true;
            Current.Shutdown();
        }

        /// <summary>
        /// Unhandled Exception Event handler which is called if an exception occures and is not captured.
        /// Shows the exception to the user, logs it and closes application as the exception is unhandled as the state of the application is unknown.
        /// </summary>
        /// <param name="sender">Application object</param>
        /// <param name="e">Unhandled Exception Event Arguments</param>
        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var ex = e.ExceptionObject as Exception;

            GlobalExceptionShowException(ex);
            
            Current.Shutdown();
        }

        /// <summary>
        /// Shows a message to the user and logs it to the logger.
        /// </summary>
        /// <param name="ex">Exception object to be logged</param>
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

    }
}
