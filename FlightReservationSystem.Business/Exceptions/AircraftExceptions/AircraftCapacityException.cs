namespace FlightReservationSystem.Business.Exceptions.AircraftExceptions;

public class AircraftCapacityException : Exception
{
    public AircraftCapacityException(string message) : base(message)
    {
    }
}
