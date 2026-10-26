namespace FlightReservationSystem.Business.Exceptions;

public class CannotBeChangedException : Exception
{
    public CannotBeChangedException(string message) : base(message)
    {
    }
}
