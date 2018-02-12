using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna
{
    class TextBuilder
    {
        public string Build(Baton batonData)
        {
            var sb = new StringBuilder();

            sb.AppendLine($"Flight Log -- from FS-Duenna v");
            sb.AppendLine("-----------------------------------------------------------");
            sb.AppendLine("Please do not change anything below this line.");
            sb.AppendLine("[CERTIFY]");
            sb.AppendLine("Simulation:");
            sb.AppendLine($"  FSUIPC Version :           ");



            return string.Empty;
        }

    }
}
