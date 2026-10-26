namespace FlightReservationSystem.Business.Exceptions.PassengerExceptions;

public class MustBeAValidEmailAdressException : Exception
{
    public MustBeAValidEmailAdressException(string message) : base(message)
    {
    }
}
