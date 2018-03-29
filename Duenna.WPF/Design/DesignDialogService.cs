using Duenna.WPF.Interfaces;
using Duenna.WPF.Services;

namespace Duenna.WPF.Design
{
    public sealed class DesignDialogService : IDialogService
    {
        public DialogResult ShowError(string dialogText, string dialogCaption)
        {
            return DialogResult.OK;
        }

        public DialogResult ShowMessage(string dialogText, string dialogCaption, DialogButton dialogButton, DialogIcon dialogIcon)
        {
            return DialogResult.OK;
        }
    }

}
