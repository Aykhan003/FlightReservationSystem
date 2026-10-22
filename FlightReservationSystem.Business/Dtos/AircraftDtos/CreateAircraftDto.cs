using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Business.Dtos.AircraftDtos;

public class CreateAircraftDto
{
    public string Model { get; set; } = null!;
    public string RegistrationNumber { get; set; } = null!;
    public int Capacity { get; set; }
    public int BusinessClassSeats { get; set; }
    public int EconomyClassSeats { get; set; }
}