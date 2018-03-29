using Duenna.WPF.Interfaces;
using System.Windows;

namespace Duenna.WPF.Services
{
    class WindowManager : IWindowManager
    {
        private readonly IWindowFactory windowFactory;

        public WindowManager(IWindowFactory factory)
        {
            windowFactory = factory;
        }

        public void CloseWindow(string view)
        {
            var window = GetWindow(view);
            window.Close();
        }

        public void ShowModalDialog(string view)
        {
            var window = GetWindow(view);
            window.ShowDialog();
        }

        public void ShowWindow(string view)
        {
            var window = GetWindow(view);
            window.Show();
            window.Activate();
        }

        private Window GetWindow(string view)
        {
            var window = windowFactory.CreateWindow(view);
            window.Owner = Application.Current.MainWindow;
            window.ShowActivated = true;
            return window;
        }
    }
}
