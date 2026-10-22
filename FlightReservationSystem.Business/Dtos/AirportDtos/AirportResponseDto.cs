namespace FlightReservationSystem.Business.Dtos.AirportDtos;

public class AirportResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string City { get; set; } = null!;
    public string Country { get; set; } = null!;
}
