using EW.FlightSimulator.Common.Interfaces;
using System.Drawing;
using System.Threading.Tasks;

namespace EW.Duenna.Interfaces
{
    public interface IImageBuilder
    {
        IExpectBatonData Initialize();
        void AttachLogger(ILogger logger);
    }

    public interface IExpectBatonData
    {
        IExpectImageBuilder AddBatonData(Baton batondata);
    }
    
    public interface IExpectImageBuilder
    {
        Task<Image> BuildAsync();
        Image Build();
    }

}