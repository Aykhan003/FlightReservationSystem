namespace FlightReservationSystem.Business.Exceptions.AircraftExceptions;

public class InvalidAircraftIdException : Exception
{
    public InvalidAircraftIdException(string message) : base(message)
    {
    }
}
