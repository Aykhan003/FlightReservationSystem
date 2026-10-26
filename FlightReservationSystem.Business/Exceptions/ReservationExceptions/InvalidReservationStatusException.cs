namespace FlightReservationSystem.Business.Exceptions.ReservationExceptions;

public class InvalidReservationStatusException : Exception
{
    public InvalidReservationStatusException(string message) : base(message)
    {
    }
}
