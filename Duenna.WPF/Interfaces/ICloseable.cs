using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
}
