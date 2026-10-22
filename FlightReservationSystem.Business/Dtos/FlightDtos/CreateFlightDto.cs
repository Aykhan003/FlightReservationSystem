namespace FlightReservationSystem.Business.Dtos.FlightDtos;

public class CreateFlightDto
{
    public string FlightNumber { get; set; } = null!;
    public int AircraftId { get; set; }
    public int DepartureAirportId { get; set; }
    public int ArrivalAirportId { get; set; }
    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }
}
