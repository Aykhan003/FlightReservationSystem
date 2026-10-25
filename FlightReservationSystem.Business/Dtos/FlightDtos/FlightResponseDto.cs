using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Business.Dtos.FlightDtos;

public class FlightResponseDto
{
    public int Id { get; set; }
    public string FlightNumber { get; set; } = null!;
    public string AircraftModel { get; set; } = null!;
    public string? DepartureAirport { get; set; }
    public string? ArrivalAirport { get; set; }
    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }
    public FlightStatus Status { get; set; }
}
