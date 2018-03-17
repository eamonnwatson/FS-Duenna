using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.FlightSimulator.Common.Configuration
{
    public class ConfigMessage : IEnumerable<Config>, IReadOnlyCollection<Config>
    {
        private List<Config> configs;

        public int Count 
            => configs.Count;

        public ConfigMessage()
        {
            configs = new List<Config>();
        }

        public void Add(Config item)
        {
            configs.Add(item);
        }

        public void AddRange(IEnumerable<Config> config)
        {
            configs.AddRange(config);
        }

        public void Clear()
        {
            configs.Clear();
        }

        public IEnumerator<Config> GetEnumerator()
            => configs.GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator()
            => configs.GetEnumerator();

        public override string ToString()
        {
            var sb = new StringBuilder();
            foreach (var item in configs)
            {
                if (!item.IsValid)
                {
                    sb.AppendLine($"  {item.Item}: {item.Value} [NOT OK - SHOULD BE {item.ExpectedValue}]");
                }
            }

            return sb.ToString();
        }

    }
}
