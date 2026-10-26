namespace FlightReservationSystem.Business.Exceptions.TicketExceptions;

public class InvalidTicketIdException : Exception
{
    public InvalidTicketIdException(string message) : base(message)
    {
    }
}
