using EW.Duenna.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna.Rules
{
    class RuleResult
    {
        public FlightStatus Status { get; set; } = FlightStatus.VALID;
        public string Message { get; set; }
    }
}
