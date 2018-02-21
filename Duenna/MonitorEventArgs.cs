using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna
{
    public class MonitorEventArgs : EventArgs
    {
        public MonitorData Data { get; }

        public MonitorEventArgs(MonitorData data)
        {
            Data = data;
        }
    }

    public class ValidationEventArgs : EventArgs
    {
        public Image ValidationImage { get; }
        public string ValidationText { get; }

        public ValidationEventArgs(Image image, string text)
        {
            ValidationImage = image;
            ValidationText = text;
        }
    }
    
}
