using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Business.Dtos.FlightDtos;

public class FlightSearchDto
{
    public string DepartureAirportCode { get; set; } = null!;
    public string ArrivalAirportCode { get; set; } = null!;
    public DateTime DepartureDate { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public ClassType ClassType { get; set; }
}
