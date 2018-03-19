using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Duenna.WPF.Interfaces
{
    /// <summary>
    /// Interface to show File and Folder Dialog boxes
    /// </summary>
    public interface IOService
    {
        string ShowFolderBrowserWindow();
        string ShowFileDialog();
    }
}
