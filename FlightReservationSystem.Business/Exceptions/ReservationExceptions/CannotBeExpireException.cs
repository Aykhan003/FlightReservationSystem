namespace FlightReservationSystem.Business.Exceptions.ReservationExceptions;

public class CannotBeExpireException : Exception
{
    public CannotBeExpireException(string message) : base(message)
    {
    }
}
