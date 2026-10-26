namespace FlightReservationSystem.Business.Exceptions;

public class CannotBeEmptyException : Exception
{
    public CannotBeEmptyException(string message) : base(message)
    {
    }
}
