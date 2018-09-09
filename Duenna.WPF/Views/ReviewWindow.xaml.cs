using Duenna.WPF.Interfaces;
using System.Windows;
using System.Windows.Input;

namespace Duenna.WPF
{
    /// <summary>
    /// Interaction logic for ReviewWindow.xaml
    /// </summary>
    public partial class ReviewWindow : Window, ICloseable
    {
        public ReviewWindow()
        {
            InitializeComponent();
        }

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                DragMove();
        }

    }
}
