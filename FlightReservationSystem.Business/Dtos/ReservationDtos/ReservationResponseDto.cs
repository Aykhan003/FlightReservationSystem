using FlightReservationSystem.Entity;
using FlightReservationSystem.Entity.Enums;
using FlightReservationSystem.Business.Dtos.TicketDtos;

namespace FlightReservationSystem.Business.Dtos.ReservationDtos;

public class ReservationResponseDto
{
    public int Id { get; set; }
    public string ReservationCode { get; set; } = null!;
    public string PassengerName { get; set; } = null!;
    public string FlightNumber { get; set; } = null!;
    public DateTime ReservationDate { get; set; }
    public decimal TotalPrice { get; set; }
    public ReservationStatus Status { get; set; }
    public List<TicketResponseDto> Tickets { get; set; } = new List<TicketResponseDto>();

}
