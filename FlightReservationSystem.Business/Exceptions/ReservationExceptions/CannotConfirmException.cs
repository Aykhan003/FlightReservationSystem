namespace FlightReservationSystem.Business.Exceptions.ReservationExceptions;

public class CannotConfirmException : Exception
{
    public CannotConfirmException(string message) : base(message)
    {
    }
}
