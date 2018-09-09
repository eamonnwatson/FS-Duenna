using Duenna.WPF.Interfaces;
using System.Windows;
using System.Windows.Input;

namespace Duenna.WPF
{
    /// <summary>
    /// Interaction logic for AboutView.xaml
    /// </summary>
    public partial class AboutView : Window, ICloseable
    {
        public AboutView()
        {
            InitializeComponent();
        }

        private void AboutWindow_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                DragMove();
        }
    }
}
