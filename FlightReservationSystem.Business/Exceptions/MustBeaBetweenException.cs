namespace FlightReservationSystem.Business.Exceptions;

public class MustBeaBetweenException : Exception
{
    public MustBeaBetweenException(string message) : base(message)
    {
    }
}
