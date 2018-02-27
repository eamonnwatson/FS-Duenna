using Duenna.WPF.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Duenna.WPF.Interfaces
{
    /// <summary>
    /// Interface to allow dialog boxes
    /// </summary>
    public interface IDialogService
    {
        DialogResult ShowError(string dialogText, string dialogCaption);
        DialogResult ShowMessage(string dialogText, string dialogCaption, DialogButton dialogButton, DialogIcon dialogIcon);
    }
}
