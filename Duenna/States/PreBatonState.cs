using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EW.FlightSimulator.Common.Data;
using EW.FlightSimulator.AirportFinder;
using EW.Duenna.Rules;
using EW.Duenna.Enums;
using System.Drawing;

namespace EW.Duenna.States
{
    sealed class PreBatonState : State
    {
        private IRule[] rules = new IRule[] 
        {
            new AircraftConfigValidRule(),
            new CrashedRule(),
            new FSINIValidRule(),
            new OnGroundRule(),
            new PausedRule(),
            new ReadyRule(),
            new SimRateRule(),
            new SlewRule(),
        };

        public PreBatonState(StateConstructorData data) : base(data)
        { }

        protected override State GetState(FSData data)
        {
            foreach (var item in rules)
            {
                var result = item.ProcessRule(data);
                if (!string.IsNullOrWhiteSpace(result.Message))
                    outputMonitorData.Messages.Add(result.Message);

                if (result.Status > outputMonitorData.FlightStatus)
                    outputMonitorData.FlightStatus = result.Status;

            }

            if (configuration.DisableAutopilot && (data.Aircraft.AutopilotMaster || data.Aircraft.AutoThrottleMaster))
                data.SimConnector.SetAutopilot(false);

            outputMonitorData.State = DuennaState.PRE_BATON;

            if (outputMonitorData.FlightStatus != FlightStatus.VALID)
                return this;

            if (outputMonitorData.GroundSpeed.TotalKnots > 5)
            {
                if (configuration.AutoBaton)
                    return new BatonArmedState(new StateConstructorData() { Baton = baton, DuennaConfiguration = configuration, ValidationMethod = triggerValidation });
                else
                {
                    outputMonitorData.FlightStatus = FlightStatus.INVALID;
                    outputMonitorData.Messages.Add("Aircraft > 5 knots");
                    return this;
                }
            }

            if (start)
            {
                start = false;
                StartBaton(data);
                return new BatonRunningState(new StateConstructorData() { Baton = baton, DuennaConfiguration = configuration, ValidationMethod = triggerValidation });
            }

            return this;
        }
    }
}
