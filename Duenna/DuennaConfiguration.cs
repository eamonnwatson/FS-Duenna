using EW.Duenna.Builders;
using EW.Duenna.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna
{
    class DuennaConfiguration
    {
        public bool AutoBaton { get; set; }
        public bool DisableAutopilot { get; set; }
        public ITextBuilder TextBuilder { get; set; }
        public IImageBuilder ImageBuilder { get; set; }
    }
}
