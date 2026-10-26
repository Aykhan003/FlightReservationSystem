namespace FlightReservationSystem.Business.Exceptions.FlightExceptions;

public class FlightStatusException : Exception
{
    public FlightStatusException(string message) : base(message)
    {
    }
}
