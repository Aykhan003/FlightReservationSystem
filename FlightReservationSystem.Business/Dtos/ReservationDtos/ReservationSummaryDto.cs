using FlightReservationSystem.Entity;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Business.Dtos.ReservationDtos;

public class ReservationSummaryDto
{
    public int Id { get; set; }
    public string ReservationCode { get; set; } = null!;
    public string PassengerName { get; set; } = null!;
    public string FlightNumber { get; set; } = null!;
    public DateTime ReservationDate { get; set; }
    public decimal TotalPrice { get; set; }
    public ReservationStatus Status { get; set; }
}
