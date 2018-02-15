using System.Drawing;

namespace EW.Duenna.Interfaces
{
    interface IImageBuilder
    {
        IExpectImageBuilder AddBatonData(Baton batondata);
    }
    
    interface IExpectImageBuilder
    {
        Image Build();
    }

}