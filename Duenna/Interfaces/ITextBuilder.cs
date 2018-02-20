using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna.Interfaces
{
    interface ITextBuilder
    {
        IExpectTextBuilder AddBatonData(Baton batondata);
    }

    interface IExpectTextBuilder
    {
        string Build();
    }
}
