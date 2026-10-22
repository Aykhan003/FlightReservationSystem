using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Business.Dtos.FlightPriceRuleDtos;

public class CreateFlightPriceRuleDto
{
    public int FlightId { get; set; }
    public ClassType ClassType { get; set; }
    public decimal BasePrice { get; set; }
    public int AvailableSeatLimit { get; set; }
    public decimal DiscountPercentage { get; set; }
}
