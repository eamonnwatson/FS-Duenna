using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Enums
{
    public enum FlightSimVersion
    {
        UNKNOWN,
        FS9,
        FSX,
        FSX_SE,
        P3Dv1,
        P3Dv2,
        P3Dv3,
        P3Dv4
    }

    /// <summary>
    /// Cardinal Direction 
    /// </summary>
    public enum Cardinal
    {
        /// <summary>North</summary>
        N,
        /// <summary>North by Northeast</summary>
        NNE,
        /// <summary>Northeast</summary>
        NE,
        /// <summary>Easy by Northeast</summary>
        ENE,
        /// <summary>East</summary>
        E,
        /// <summary>East by Southeast</summary>
        ESE,
        /// <summary>Southeast</summary>
        SE,
        /// <summary>South by Southeast</summary>
        SSE,
        /// <summary>South</summary>
        S,
        /// <summary>South by Southwest</summary>
        SSW,
        /// <summary>Southwest</summary>
        SW,
        /// <summary>West by Southwest</summary>
        WSW,
        /// <summary>West</summary>
        W,
        /// <summary>West by Northwest</summary>
        WNW,
        /// <summary>Northwest</summary>
        NW,
        /// <summary>North by Northwest</summary>
        NNW
    }

    /// <summary>
    /// Season Type
    /// </summary>
    public enum Season
    {
        WINTER = 0,
        SPRING = 1,
        SUMMER = 2,
        FALL = 3
    }

    /// <summary>
    /// Time of Day Type
    /// FS9 (Dawn and Dusk are 2, and night is 4)
    /// </summary>
    public enum TimeofDay
    {
        DAWN = 0,
        DAY = 1,
        DUSK = 2,
        NIGHT = 3
    }

    public enum EngineType
    {
        PISTON = 0,
        JET = 1,
        SAILPLANE = 2,
        HELO = 3,
        ROCKET = 4,
        TURBOPROP = 5
    }

    public enum CloudOkta
    {
        SKC,
        FEW,
        SCT,
        BKN,
        OVC
    }


}
