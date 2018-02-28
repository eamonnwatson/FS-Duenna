using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace System
{
    public static class Extensions
    {
        public static string ToLongString(this DateTime dateTime)
            => dateTime.ToString("yyyy-MM-dd HH:mm:ss");

        public static string ToShortString(this DateTime dateTime)
            => dateTime.ToString("yyyy-MM-dd");
    }
}
