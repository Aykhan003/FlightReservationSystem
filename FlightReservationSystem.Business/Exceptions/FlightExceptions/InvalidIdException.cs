namespace FlightReservationSystem.Business.Exceptions.FlightExceptions;

public class InvalidIdException : Exception
{
    public InvalidIdException(string message) : base(message)
    {
    }
}
