using EW.Duenna.Interfaces;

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
