using Duenna.WPF.Interfaces;
using Duenna.WPF.Model;
using Duenna.WPF.ViewModel;
using GalaSoft.MvvmLight.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Duenna.WPF
{
    /// <summary>
    /// Interaction logic for SettingsView.xaml
    /// </summary>
    public partial class SettingsView : Window, ICloseable
    {
        public SettingsView()
        {
            InitializeComponent();
            Messenger.Default.Register<PasswordNotification>(this, SetPassword);
            ((SettingsViewModel)DataContext).LoadSettings();
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                DragMove();
        }

        private void SetPassword(PasswordNotification msg)
        {
            TrackingPasswordBox.Password = msg.Password;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext == null)
                return;

            ((dynamic)DataContext).TextPassword = ((PasswordBox)sender).Password;
        }

    }
}
