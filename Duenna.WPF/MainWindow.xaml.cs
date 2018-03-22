using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Duenna.WPF.Interfaces;
using Duenna.WPF.Model;
using Duenna.WPF.ViewModel;
using GalaSoft.MvvmLight.Messaging;

namespace Duenna.WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, ICloseable
    {
        private bool alwaysOnTop;

        /// <summary>
        /// Initializes a new instance of the MainWindow class.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            Closing += (s, e) => ViewModelLocator.Cleanup();
            Messenger.Default.Register<PasswordNotification>(this, SetPassword);
        }

        private void SetPassword(PasswordNotification msg)
        {
            TrackingPasswordBox.Password = msg.Password;
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                DragMove();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
            => WindowState = WindowState.Minimized;

        private void OnTopButton_Click(object sender, RoutedEventArgs e)
        {
            Topmost = alwaysOnTop = !alwaysOnTop;
            var newBackground = alwaysOnTop ? Application.Current.FindResource("NavButton.Clicked") as Brush : Application.Current.FindResource("Background") as Brush;
            OnTopButton.Background = newBackground;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext == null)
                return;

            ((dynamic)DataContext).Settings.TextPassword = ((PasswordBox)sender).Password;
        }
    }
}