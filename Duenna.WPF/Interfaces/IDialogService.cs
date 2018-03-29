using Duenna.WPF.Services;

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
