/*
  In App.xaml:
  <Application.Resources>
      <vm:ViewModelLocatorTemplate xmlns:vm="clr-namespace:Duenna.WPF.ViewModel"
                                   x:Key="Locator" />
  </Application.Resources>
  
  In the View:
  DataContext="{Binding Source={StaticResource Locator}, Path=ViewModelName}"
*/

using System;
using Duenna.WPF.Design;
using Duenna.WPF.Interfaces;
using Duenna.WPF.Services;
using EW.Duenna;
using EW.Duenna.Interfaces;
using EW.FlightSimulator.Common.Connector;
using EW.FlightSimulator.Common.Interfaces;
using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Ioc;
using GalaSoft.MvvmLight.Messaging;
using Microsoft.Practices.ServiceLocation;

namespace Duenna.WPF.ViewModel
{
    /// <summary>
    /// This class contains static references to all the view models in the
    /// application and provides an entry point for the bindings.
    /// <para>
    /// See http://www.mvvmlight.net
    /// </para>
    /// </summary>
    public class ViewModelLocator
    {
        static ViewModelLocator()
        {
            ServiceLocator.SetLocatorProvider(() => SimpleIoc.Default);

            if (ViewModelBase.IsInDesignModeStatic)
            {
                
                if (!SimpleIoc.Default.IsRegistered<IMonitor>())
                    SimpleIoc.Default.Register<IMonitor, DesignMonitor>();
                
                SimpleIoc.Default.Register<IWindowManager, DesignWindowManager>();
                SimpleIoc.Default.Register<IDialogService, DesignDialogService>();
                SimpleIoc.Default.Register<IOService, DesignIOService>();
                SimpleIoc.Default.Register<ISettingsService, DesignSettings>();
            }
            else
            {
                SimpleIoc.Default.Register<IWindowFactory, WindowFactory>();
                SimpleIoc.Default.Register<IWindowManager, WindowManager>();
                SimpleIoc.Default.Register<IDialogService, DialogService>();
                SimpleIoc.Default.Register<IOService, FileDialogService>();
            }

            SimpleIoc.Default.Register<MainViewModel>();
            SimpleIoc.Default.Register<AboutViewModel>();
            SimpleIoc.Default.Register<ReviewViewModel>();
            SimpleIoc.Default.Register<SettingsViewModel>();
        }

        /// <summary>
        /// Gets the Main property.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance",
            "CA1822:MarkMembersAsStatic",
            Justification = "This non-static member is needed for data binding purposes.")]
        public MainViewModel Main
            => ServiceLocator.Current.GetInstance<MainViewModel>();

        public AboutViewModel About
            => ServiceLocator.Current.GetInstance<AboutViewModel>();

        public ReviewViewModel Review
            => ServiceLocator.Current.GetInstance<ReviewViewModel>();

        public SettingsViewModel Settings
            => ServiceLocator.Current.GetInstance<SettingsViewModel>();

        /// <summary>
        /// Cleans up all the resources.
        /// </summary>
        public static void Cleanup()
        {
            Messenger.Default.Send(new NotificationMessage("CLEANUP"));
        }
    }
}