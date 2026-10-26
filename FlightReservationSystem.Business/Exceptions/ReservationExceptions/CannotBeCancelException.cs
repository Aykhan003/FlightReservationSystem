namespace FlightReservationSystem.Business.Exceptions.ReservationExceptions;

public class CannotBeCancelException : Exception
{
    public CannotBeCancelException(string message) : base(message)
    {
    }
}
