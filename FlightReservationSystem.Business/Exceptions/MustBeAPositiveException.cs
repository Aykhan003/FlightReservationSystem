namespace FlightReservationSystem.Business.Exceptions;

public class MustBeAPositiveException : Exception
{
    public MustBeAPositiveException(string message) : base(message)
    {
    }
}
