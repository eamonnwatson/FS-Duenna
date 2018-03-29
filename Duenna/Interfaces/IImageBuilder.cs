using EW.FlightSimulator.Common.Interfaces;
using System.Drawing;
using System.Threading.Tasks;

namespace EW.Duenna.Interfaces
{
    interface IImageBuilder
    {
        IExpectBatonData Initialize();
        void AttachLogger(ILogger logger);
    }

    interface IExpectBatonData
    {
        IExpectImageBuilder AddBatonData(Baton batondata);
    }
    
    interface IExpectImageBuilder
    {
        Task<Image> BuildAsync();
        Image Build();
    }

}