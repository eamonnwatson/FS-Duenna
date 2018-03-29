using System;
using System.Drawing;

namespace EW.Duenna
{
    public class MonitorEventArgs : EventArgs
    {
        public MonitorData Data { get; }

        internal MonitorEventArgs(MonitorData data)
        {
            Data = data;
        }
    }

    public class ValidationEventArgs : EventArgs
    {
        public Image ValidationImage { get; }
        public string ValidationText { get; }

        internal ValidationEventArgs(Image image, string text)
        {
            ValidationImage = image;
            ValidationText = text;
        }
    }
    
}
