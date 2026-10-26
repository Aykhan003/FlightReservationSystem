namespace FlightReservationSystem.Business.Exceptions.PassengerExceptions;

public class InvalidPassengerIdException : Exception
{
    public InvalidPassengerIdException(string message) : base(message)
    {
    }
}
