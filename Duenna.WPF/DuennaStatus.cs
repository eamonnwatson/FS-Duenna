using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Duenna.WPF
{
    class DuennaStatus
    {
        private IList<string> items = new List<string>();

        public void AddItem(string message)
        {
            if (!items.Contains(message, StringComparer.InvariantCultureIgnoreCase) && !string.IsNullOrWhiteSpace(message))
                items.Add(message);
        }

        public void ClearItems()
        {
            items.Clear();
        }

        public override string ToString()
        {
            return string.Join(Environment.NewLine, items.ToArray());
        }
    }
}
