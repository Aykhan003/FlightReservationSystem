namespace FlightReservationSystem.Business.Exceptions.TicketExceptions;

public class AlreadyBookedException : Exception
{
    public AlreadyBookedException(string message) : base(message)
    {
    }
}
