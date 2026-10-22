using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Dtos.FlightDtos;

public class FlightResponseDto
{
    public int Id { get; set; }
    public string FlightNumber { get; set; } = null!;
    public string AircraftModel { get; set; } = null!;
    public int AircraftId { get; set; }
    public Airport DepartureAirport { get; set; }
    public Airport ArrivalAirport { get; set; }
    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }
}
