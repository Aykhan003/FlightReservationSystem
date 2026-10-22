using FlightReservationSystem.Entity.Common;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Entity.Models;

public class Flight : AuditEntity
{
    public string FlightNumber { get; set; } = null!;
    public int AircraftId { get; set; }
    public Aircraft Aircraft { get; set; } = null!;
    public int DepartureAirportId { get; set; }
    public Airport DepartureAirport { get; set; } = null!;
    public int ArrivalAirportId { get; set; }
    public Airport ArrivalAirport { get; set; } = null!;
    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }
    public FlightStatus Status { get; set; }

    public List<Reservation> Reservations { get; set; } = new List<Reservation>();
    public List<FlightPriceRule> FlightPriceRules { get; set; } = new List<FlightPriceRule>();
}
