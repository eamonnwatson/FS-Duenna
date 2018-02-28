using System.Runtime.InteropServices;
using System.Text;
using System;
using System.Diagnostics;

namespace EW.FlightSimulator.Common.Configuration
{
    /// <summary>
    /// Parses INI Files
    /// </summary>
    sealed class INIParser
    {
        private string _path;

        [DllImport("kernel32")] private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

        /// <summary>
        /// Created a new INI Parser
        /// </summary>
        /// <param name="path">The full path to the file being parsed</param>
        public INIParser(string path)
            => _path = path;

        /// <summary>
        /// Parses the file to grab specified value
        /// </summary>
        /// <param name="section">INI Secion parameter (usually represented in INI file as [Section])</param>
        /// <param name="key">The specific key being queried</param>
        /// <returns>The Value found in the INI File (without comments)</returns>
        public string ReadValue(string section, string key)
        {
            StringBuilder temp = new StringBuilder(255);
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
