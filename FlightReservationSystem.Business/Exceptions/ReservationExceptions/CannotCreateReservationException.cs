namespace FlightReservationSystem.Business.Exceptions.ReservationExceptions;

public class CannotCreateReservationException : Exception
{
    public CannotCreateReservationException(string message) : base(message)
    {
    }
}
