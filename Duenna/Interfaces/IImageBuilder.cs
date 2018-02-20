using System.Drawing;

namespace EW.Duenna.Interfaces
{
    interface IImageBuilder
    {
        IExpectBatonData Initialize();
    }

    interface IExpectBatonData
    {
        IExpectImageBuilder AddBatonData(Baton batondata);
    }
    
    interface IExpectImageBuilder
    {
        Image Build();
    }

}