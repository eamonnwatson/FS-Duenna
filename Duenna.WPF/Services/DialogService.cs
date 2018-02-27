using Duenna.WPF.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Duenna.WPF.Services
{
    /// <summary>
    /// Dialog Result values, will match the actual dialog result values
    /// </summary>
    public enum DialogResult
    {
        Cancel = 2,
        No = 7,
        None = 0,
        OK = 1,
        Yes = 6
    }

    /// <summary>
    /// Dialog Button values, will match the actual dialog button values
    /// </summary>
    public enum DialogButton
    {
        OK = 0,
        OKCancel = 1,
        YesNo = 4,
        YesNoCancel = 3
    }

    /// <summary>
    /// Dialog Icon values, will match the actual dialog icon values
    /// </summary>
    public enum DialogIcon
    {
        Asterisk = 64,
        Error = 16,
        Exclamation = 48,
        Hand = 16,
        Information = 64,
        None = 0,
        Question = 32,
        Stop = 16,
        Warning = 48
    }

    /// <summary>
    /// Dialog Service that implements the dialog service interface.  This will actually show dialog boxes.
    /// </summary>
    public sealed class DialogService : IDialogService
    {
        /// <summary>
        /// Shows Error messages using the MessageBox Class
        /// </summary>
        /// <param name="dialogText">Text Output</param>
        /// <param name="dialogCaption">Dialogbox Caption</param>
        /// <returns>Returns a result value based on the users interaction</returns>
        public DialogResult ShowError(string dialogText, string dialogCaption)
        {
            return (DialogResult)MessageBox.Show(dialogText, dialogCaption, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        /// <summary>
        /// Shows messages to the user using the MessageBox Class
        /// </summary>
        /// <param name="dialogText">Text Output</param>
        /// <param name="dialogCaption">Dialogbox Caption</param>
        /// <param name="dialogButton">Dialogbox Buttons</param>
        /// <param name="dialogIcon">Dialogbox Icons</param>
        /// <returns>Returns a result value based on the users interaction</returns>
        public DialogResult ShowMessage(string dialogText, string dialogCaption, DialogButton dialogButton, DialogIcon dialogIcon)
        {
            return (DialogResult)MessageBox.Show(dialogText, dialogCaption, (MessageBoxButton)dialogButton, (MessageBoxImage)dialogIcon);
        }
    }
}
