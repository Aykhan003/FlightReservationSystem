using FlightReservationSystem.Entity.Common;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Entity.Models;

public class Aircraft : AuditEntity
{
    public string Model { get; set; } = null!;
    public string RegistrationNumber { get; set; } = null!;
    public int Capacity { get; set; }
    public int BusinessClassSeats { get; set; }
    public int EconomyClassSeats { get; set; }
    public AircraftStatus Status { get; set; }

    public List<Flight> Flights { get; set; } = new List<Flight>();
}
