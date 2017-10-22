using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna
{
    public class MaxValue
    {
        public double Value { get; private set; }

        public void SetValue(double value)
        {
            if (value > Value)
                Value = value;
        }
    }
}
