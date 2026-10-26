namespace FlightReservationSystem.Business.Exceptions.TicketExceptions;

public class InvalidTicketStatusException : Exception
{
    public InvalidTicketStatusException(string message) : base(message)
    {
    }
}
