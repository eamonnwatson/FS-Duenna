using EW.FlightSimulator.Common.Interfaces;
using System.Drawing;
using System.Threading.Tasks;

namespace EW.Duenna.Interfaces
{
    public interface IImageBuilder
    {
        void AttachLogger(ILogger logger);
        Task<Image> BuildAsync(Baton batondata);
        Image Build(Baton batondata);
        void ReInitialize();
    }

}