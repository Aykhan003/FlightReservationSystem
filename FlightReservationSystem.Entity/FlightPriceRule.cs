using FlightReservationSystem.Entity.Common;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Entity;

public class FlightPriceRule : AuditEntity
{
    public int FlightId { get; set; }
    public ClassType ClassType { get; set; }
    public decimal BasePrice { get; set; }
    public int AvailableSeatLimit { get; set; }
    public decimal DiscountPercentage { get; set; }
}
