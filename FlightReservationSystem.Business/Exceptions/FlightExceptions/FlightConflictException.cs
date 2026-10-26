namespace FlightReservationSystem.Business.Exceptions.FlightExceptions;

public class FlightConflictException : Exception
{
    public FlightConflictException(string message) : base(message)
    {
    }
}
