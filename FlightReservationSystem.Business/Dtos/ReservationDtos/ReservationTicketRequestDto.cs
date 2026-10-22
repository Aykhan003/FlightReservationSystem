using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Business.Dtos.ReservationDtos;

public class ReservationTicketRequestDto
{
    public string SeatNumber { get; set; } = null!;
    public ClassType ClassType { get; set; }
}
