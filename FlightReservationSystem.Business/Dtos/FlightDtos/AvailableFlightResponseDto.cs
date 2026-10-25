using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Dtos.FlightDtos;

public class AvailableFlightResponseDto
{
    public int FlightId { get; set; }
    public string FlightNumber { get; set; } = null!;
    public string? DepartureAirport { get; set; }
    public string? ArrivalAirport { get; set; }
    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }
    public int AvailableBusinessClassSeats { get; set; }
    public int AvailableEconomyClassSeats { get; set; }
    public decimal MinimumPrice { get; set; }
}
