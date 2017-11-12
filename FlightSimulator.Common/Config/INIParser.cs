using System.Runtime.InteropServices;
using System.Text;
using System;

namespace EW.FlightSimulator.Common.Config
{
    public class INIParser
    {
        private string _path;

        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

        public INIParser(string path)
        {
            _path = path;
        }

        public string ReadValue(string section, string key)
        {
            StringBuilder temp = new StringBuilder();
            int i = GetPrivateProfileString(section, key, "", temp, 255, _path);
            return StripComments(temp.ToString());
        }

        private string StripComments(string value)
        {
            if (value.Contains(";"))
                return value.Substring(0, value.IndexOf(";")).Trim();

            if (value.Contains(@"//"))
                return value.Substring(0, value.IndexOf(@"//")).Trim();

            return value.Trim();
        }
    }
}
