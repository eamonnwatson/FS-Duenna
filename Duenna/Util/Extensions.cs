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

        public static string StringToBinary(string data)
        {
            var sb = new StringBuilder();

            foreach (var item in data.ToCharArray())
            {
                sb.Append(Convert.ToString(item, 2).PadLeft(8, '0'));
            }
            return sb.ToString();
        }

        public static string BinaryToString(string data)
        {
            var byteList = new List<byte>();

            for (int i = 0; i < data.Length; i += 8)
            {
                byteList.Add(Convert.ToByte(data.Substring(i, 8), 2));
            }

            return Encoding.ASCII.GetString(byteList.ToArray());
        }
    }
}
