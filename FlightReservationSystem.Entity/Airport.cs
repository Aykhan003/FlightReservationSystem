using FlightReservationSystem.Entity.Common;

namespace FlightReservationSystem.Entity;

public class Airport : AuditEntity
{
    public string Name { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string City { get; set; } = null!;
    public string Country { get; set; } = null!;
}
