namespace FlightReservationSystem.Business.Exceptions.FlightExceptions;

public class FlightValidationException : Exception
{
    public FlightValidationException(string message) : base(message)
    {
    }
}
