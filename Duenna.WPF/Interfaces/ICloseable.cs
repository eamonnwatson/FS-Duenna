namespace Duenna.WPF.Interfaces
{
    /// <summary>
    /// Defines Methods to allow Closing forms using MVVM
    /// </summary>
    public interface ICloseable
    {
        /// <summary>
        /// Closes the form
        /// </summary>
        void Close();
    }

    public interface ICloseableAndResult : ICloseable
    {
        bool? DialogResult { get; set; }
    }
}
