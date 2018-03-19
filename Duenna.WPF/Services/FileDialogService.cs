using Duenna.WPF.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;
using System.Windows.Forms;

namespace Duenna.WPF.Services
{
    class FileDialogService : IOService
    {
        public string ShowFileDialog()
        {
            var dlg = new Microsoft.Win32.OpenFileDialog()
            {
                DefaultExt = "*.cfg",
                Multiselect = false,
                Filter = "Config Files|*.cfg",
                CheckFileExists = true,
                CheckPathExists = true,
            };

            var result = dlg.ShowDialog();

            if (result.HasValue && result.Value == true)
                return dlg.FileName;

            return string.Empty;
        }

        public string ShowFolderBrowserWindow()
        {
            var folder = new FolderBrowserDialog
            {
                Description = "Please Select Folder for data files to be output",
                ShowNewFolderButton = false
            };

            var result = folder.ShowDialog();

            if (result == System.Windows.Forms.DialogResult.OK)
                return folder.SelectedPath;
            else
                return string.Empty;


        }
    }
}
