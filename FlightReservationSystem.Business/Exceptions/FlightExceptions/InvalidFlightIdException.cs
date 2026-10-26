namespace FlightReservationSystem.Business.Exceptions.FlightExceptions;

public class InvalidFlightIdException : Exception
{
    public InvalidFlightIdException(string message) : base(message)
    {
    }
}
