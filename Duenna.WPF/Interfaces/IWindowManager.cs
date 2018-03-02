using GalaSoft.MvvmLight;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Duenna.WPF.Interfaces
{
    /// <summary>
    /// Management of window creation and lifecycles
    /// </summary>
    public interface IWindowManager
    {
        void ShowWindow(string view);

        void CloseWindow(string view);

        void ShowModalDialog(string view);
    }
}
