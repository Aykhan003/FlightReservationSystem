using FlightReservationSystem.Entity.Common;

namespace FlightReservationSystem.Entity.Models;

public class Passenger : AuditEntity
{
    public string FullName { get; set; } = null!;
    public string PassportNumber { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }

    public List<Reservation> Reservations { get; set; } = new List<Reservation>();
}
