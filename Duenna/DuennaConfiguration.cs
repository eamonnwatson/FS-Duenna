using EW.Duenna.Builders;
using EW.Duenna.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna
{
    class DuennaConfiguration
    {
        public bool AutoBaton { get; set; }
        public bool DisableAutopilot { get; set; }
        public bool StartBaton { get; set; }
        public bool StopBaton { get; set; }
        public ITextBuilder TextBuilder { get; set; }
        public IImageBuilder ImageBuilder { get; set; }
        public EventHandler<ValidationEventArgs> ValidationEvent { get; set; }
    }
}
