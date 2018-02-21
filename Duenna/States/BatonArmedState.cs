using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.Duenna.Enums;
using EW.Duenna.Rules;
using EW.FlightSimulator.AirportFinder;
using EW.FlightSimulator.Common.Data;

namespace EW.Duenna.States
{
    internal class BatonArmedState : State
    {
        private IRule[] rules = new IRule[]
        {
            new SlewRule(),
            new PausedRule(),
            new CrashedRule(),
            new SimRateRule(),
            new JumpedRule(),
            new RefuelledRule(),
        };

        public BatonArmedState(StateConstructorData data) : base(data)
        { }

        protected override State GetState(FSData data)
        {
            // Default to caution status in baton armed state
            outputMonitorData.FlightStatus = FlightStatus.CAUTION;

            foreach (var item in rules)
            {
                var result = item.ProcessRule(data);
                if (!string.IsNullOrWhiteSpace(result.Message))
                    outputMonitorData.Messages.Add(result.Message);

                if (result.Status > outputMonitorData.FlightStatus)
                    outputMonitorData.FlightStatus = result.Status;

            }

            outputMonitorData.State = DuennaState.BATON_ARMED;

            // If rules violated, put back in pre-baton state but disarm autobaton.
            if (outputMonitorData.FlightStatus == FlightStatus.INVALID)
            {
                configuration.AutoBaton = false;
                return new PreBatonState(new StateConstructorData() { Baton = baton, DuennaConfiguration = configuration, ValidationMethod = triggerValidation });
            }

            // Aircraft slowed down, put back into prebaton state
            if (data.Aircraft.GroundSpeed.TotalKnots < 5)
                return new PreBatonState(new StateConstructorData() { Baton = baton, DuennaConfiguration = configuration, ValidationMethod = triggerValidation });

            // aircraft has reached 50 knots and is still armed, start the baton.
            if (data.Aircraft.GroundSpeed.TotalKnots >= 50 && outputMonitorData.FlightStatus == FlightStatus.CAUTION)
            {
                StartBaton(data);
                return new BatonRunningState(new StateConstructorData() { Baton = baton, DuennaConfiguration = configuration, ValidationMethod = triggerValidation });
            }

            return this;
        }
    }
}
