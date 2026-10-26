namespace FlightReservationSystem.Business.Exceptions.AirportExceptions;

public class InvalidAirportIdException : Exception
{
    public InvalidAirportIdException(string message) : base(message)
    {
    }
}
