using FlightReservationSystem.Entity.Common;

namespace FlightReservationSystem.Entity.Models;

public class Airport : AuditEntity
{
    public string Name { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string City { get; set; } = null!;
    public string Country { get; set; } = null!;

    public List<Flight> DepartureFlights { get; set; } = new List<Flight>();
    public List<Flight> ArrivalFlights { get; set; } = new List<Flight>();
}
