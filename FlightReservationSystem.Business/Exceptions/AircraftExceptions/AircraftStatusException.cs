namespace FlightReservationSystem.Business.Exceptions.AircraftExceptions;

public class AircraftStatusException : Exception
{
    public AircraftStatusException(string message) : base(message)
    {
    }
}
