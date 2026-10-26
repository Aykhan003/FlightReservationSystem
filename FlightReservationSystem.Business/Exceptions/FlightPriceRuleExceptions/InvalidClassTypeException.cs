namespace FlightReservationSystem.Business.Exceptions.FlightPriceRuleExceptions;

public class InvalidClassTypeException : Exception
{
    public InvalidClassTypeException(string message) : base(message)
    {
    }
}
