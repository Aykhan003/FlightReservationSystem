using FlightReservationSystem.Entity.Common;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Entity;

public class Ticket : AuditEntity
{
    public int ReservationId { get; set; }
    public int SeatNumber { get; set; }
    public ClassType ClassType { get; set; }
    public decimal BasePrice { get; set; }
    public decimal FinalPrice { get; set; }
    public TicketStatus Status { get; set; }
}
