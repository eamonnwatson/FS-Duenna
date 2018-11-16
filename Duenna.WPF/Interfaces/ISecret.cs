using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Duenna.WPF.Interfaces
{
    interface ISecret
    {
        IList<byte> MapBoxKey { get; }
    }
}
