using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.Common.Interfaces;

namespace EW.Duenna.Rules
{
    internal interface IRule
    {
        RuleResult ProcessRule(FSData data, ILogger logger);
    }
}
