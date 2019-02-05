using System;
using System.Drawing;
using System.Threading.Tasks;

namespace EW.Duenna.Map
{
    public interface IMapBuilder
    {
        void SetOptions(MapOptions options);
        void SetOptions(Action<MapOptions> configureOptions);
        Image GetLargeMap();
        Image GetSmallMap();
        Task<Image> GetLargeMapAsync();
        Task<Image> GetSmallMapAsync();
        void Reset();
    }
}