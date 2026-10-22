using FlightReservationSystem.Entity.Enums;
using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Dtos.TicketDtos;

public class BookTicketDto
{
    public int ReservationId { get; set; }
    public string SeatNumber { get; set; } = null!;
    public ClassType ClassType { get; set; }
}
