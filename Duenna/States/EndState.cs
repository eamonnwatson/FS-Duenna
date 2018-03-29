using EW.FlightSimulator.Common.Data;

namespace EW.Duenna.States
{
    internal class EndState : State
    {
        public EndState(StateConstructorData data) : base(data)
        {
            logger.Log("Starting End State", true);
        }

        protected override State GetState(FSData data)
        {
            outputMonitorData.FlightStatus = baton.FlightStatus;
            outputMonitorData.State = Enums.DuennaState.END;
            return this;
        }
    }
}
