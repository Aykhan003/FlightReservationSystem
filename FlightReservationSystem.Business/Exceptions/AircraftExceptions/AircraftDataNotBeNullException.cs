namespace FlightReservationSystem.Business.Exceptions.AircraftExceptions;

public class AircraftDataNotBeNullException : Exception
{
    public AircraftDataNotBeNullException(string message) : base(message)
    {
    }
}
