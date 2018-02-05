using EW.FlightSimulator.Common.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna.Rules
{
    internal interface IRule
    {
        RuleResult ProcessRule(SimulatorData data);
    }
}
