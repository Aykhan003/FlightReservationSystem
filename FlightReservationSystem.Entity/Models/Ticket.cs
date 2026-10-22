using FlightReservationSystem.Entity.Common;
using FlightReservationSystem.Entity.Enums;
using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Entity;

public class Ticket : AuditEntity
{
    public int ReservationId { get; set; }
    public Reservation Reservation { get; set; } = null!;
    public string SeatNumber { get; set; } = null!;
    public ClassType ClassType { get; set; }
    public decimal BasePrice { get; set; }
    public decimal FinalPrice { get; set; }
    public TicketStatus Status { get; set; }
}
