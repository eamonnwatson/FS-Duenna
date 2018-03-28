using Duenna.WPF.Interfaces;
using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Duenna.WPF.Services
{
    class WindowFactory : IWindowFactory
    {
        private IDictionary<string, Type> views = new Dictionary<string, Type>(StringComparer.InvariantCultureIgnoreCase);

        public WindowFactory()
        {
            views.Add("About", typeof(AboutView));
            views.Add("Review", typeof(ReviewWindow));
            views.Add("Settings", typeof(SettingsView));
        }

        public Window CreateWindow(string view)
        {
            var type = views[view];

            return (Window)Activator.CreateInstance(type);
        }
    }
}
