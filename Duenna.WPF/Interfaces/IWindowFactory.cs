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
