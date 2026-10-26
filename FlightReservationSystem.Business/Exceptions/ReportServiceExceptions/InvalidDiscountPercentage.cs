namespace FlightReservationSystem.Business.Exceptions.ReportServiceExceptions;

public class InvalidDiscountPercentage : Exception
{
    public InvalidDiscountPercentage(string message) : base(message)
    {
    }
}
