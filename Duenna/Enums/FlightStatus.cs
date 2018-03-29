namespace EW.Duenna.Enums
{
    public enum FlightStatus
    {
        VALID,
        CAUTION,
        INVALID,
        ABORTED,
        CRASHED
    }

    public enum DuennaState
    {
        PRE_BATON,
        BATON_ARMED,
        BATON_RUNNING,
        CRASHED,
        END,
        CONNECTION_LOST
    }
}
