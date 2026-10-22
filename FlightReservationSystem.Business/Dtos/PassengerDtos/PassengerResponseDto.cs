namespace FlightReservationSystem.Business.Dtos.PassengerDtos;

public class PassengerResponseDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string PassportNumber { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
}
