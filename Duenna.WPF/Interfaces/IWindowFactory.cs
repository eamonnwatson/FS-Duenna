using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Duenna.WPF.Interfaces
{
    /// <summary>
    /// Factory interface for creating Windows
    /// </summary>
    public interface IWindowFactory
    {
        Window CreateWindow(string view);
    }
}
