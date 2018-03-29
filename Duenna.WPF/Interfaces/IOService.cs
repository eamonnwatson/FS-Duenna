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
