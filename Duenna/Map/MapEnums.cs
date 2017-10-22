using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna.Map
{
    internal enum MapImageFormat
    {
        PNG8 = 0,
        PNG32,
        GIF,
        JPG,
        JPG_BASELINE
    }

    internal enum MapType
    {
        ROADMAP = 0,
        SATELLITE,
        TERRAIN,
        HYBRID
    }

    internal enum MarkerSize
    {
        NORMAL = 0,
        TINY,
        MID,
        SMALL
    }
}

