using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Dtos.FlightDtos;

public class AvailableFlightResponseDto
{
    public int FlightId { get; set; }
    public string FlightNumber { get; set; } = null!;
    public Airport DepartureAirport { get; set; } = null!;
    public Airport ArrivalAirport { get; set; } = null!;
    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }
    public int AvailableBusinessClassSeats { get; set; }
    public int AvailableEconomyClassSeats { get; set; }
    public decimal MinimumPrice { get; set; }
}
