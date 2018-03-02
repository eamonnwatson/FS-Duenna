using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using GalaSoft.MvvmLight.Threading;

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
        }

        private static void UIDispatcher_UnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            var ex = e.Exception;

            ShowException(ex);

            Current.Shutdown();
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var ex = e.ExceptionObject as Exception;

            ShowException(ex);

            Current.Shutdown();
        }

        private static void ShowException(Exception ex)
        {
            var message = "An unhandled exception has occured:\r\n\r\nError Message : {0}";
            if (ex.InnerException != null)
                message += "\r\nInner Exception : {1}";       

            MessageBox.Show(string.Format(message, ex.Message, ex.InnerException?.Message), "FS Duenna Unhandled Exception", MessageBoxButton.OK, MessageBoxImage.Error);

        }
    }
}
