using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Interfaces
{
    public interface IFlightPriceRuleService
    {
        Task<FlightPriceRule> AddFlightPriceRuleAsync(FlightPriceRule flightPriceRule);
        Task<List<FlightPriceRule>> GetAllFlightPriceRulesAsync();
        Task<FlightPriceRule> GetFlightPriceRuleByIdAsync(int id);
        Task<List<FlightPriceRule>> GetFlightPriceRulesByFlightIdAsync(int flightId);
        Task RemoveFlightPriceRuleAsync(int id);
        Task<FlightPriceRule> UpdateFlightPriceRuleAsync(FlightPriceRule flightPriceRule);
    }
}