using FlightReservationSystem.Entity.Common;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Entity;

public class Reservation : AuditEntity
{
    public string ReservationCode { get; set; } = null!;
    public int PassengerId { get; set; }
    public int FlightId { get; set; }
    public DateTime ReservationDate { get; set; }
    public decimal TotalPrice { get; set; }
    public ReservationStatus Status { get; set; }
}
