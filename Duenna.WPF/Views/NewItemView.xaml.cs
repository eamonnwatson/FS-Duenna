using Duenna.WPF.Interfaces;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Duenna.WPF
{
    /// <summary>
    /// Interaction logic for NewItemView.xaml
    /// </summary>
    public partial class NewItemView : Window, ICloseableAndResult
    {
        public NewItemView()
        {
            InitializeComponent();
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                DragMove();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext == null)
                return;

            ((dynamic)DataContext).Password = ((PasswordBox)sender).Password;
        }
    }
}
