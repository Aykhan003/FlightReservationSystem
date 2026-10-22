using FlightReservationSystem.Entity.Common;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Entity.Models;

public class Reservation : AuditEntity
{
    public string ReservationCode { get; set; } = null!;
    public int PassengerId { get; set; }
    public Passenger Passenger { get; set; } = null!;
    public int FlightId { get; set; }
    public Flight Flight { get; set; } = null!;
    public DateTime ReservationDate { get; set; }
    public decimal TotalPrice { get; set; }
    public string? CancelReason { get; set; }
    public ReservationStatus Status { get; set; }

    public List<Ticket> Tickets { get; set; } = new List<Ticket>();
}
