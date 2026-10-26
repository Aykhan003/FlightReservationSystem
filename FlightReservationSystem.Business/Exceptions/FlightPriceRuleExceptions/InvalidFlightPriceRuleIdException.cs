namespace FlightReservationSystem.Business.Exceptions.FlightPriceRuleExceptions;

public class InvalidFlightPriceRuleIdException : Exception
{
    public InvalidFlightPriceRuleIdException(string message) : base(message)
    {

    }
}
