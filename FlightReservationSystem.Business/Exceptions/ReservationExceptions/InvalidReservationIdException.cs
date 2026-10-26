namespace FlightReservationSystem.Business.Exceptions.ReservationExceptions;

public class InvalidReservationIdException : Exception
{
    public InvalidReservationIdException(string message) : base(message)
    {
    }
}
