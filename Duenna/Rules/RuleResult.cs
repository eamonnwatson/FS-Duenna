using EW.Duenna.Enums;

namespace EW.Duenna.Rules
{
    internal class RuleResult
    {
        public FlightStatus Status { get; set; } = FlightStatus.VALID;
        public string Message { get; set; }
        public string BatonMessage { get; set; }
    }
}
