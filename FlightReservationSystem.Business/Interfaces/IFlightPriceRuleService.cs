using FlightReservationSystem.Business.Dtos.FlightPriceRuleDtos;
using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Interfaces
{
    public interface IFlightPriceRuleService
    {
        Task<FlightPriceRuleResponseDto> AddFlightPriceRuleAsync(CreateFlightPriceRuleDto createFlightPriceRuleDto);
        Task<List<FlightPriceRuleResponseDto>> GetAllFlightPriceRulesAsync();
        Task<FlightPriceRuleResponseDto> GetFlightPriceRuleByIdAsync(int id);
        Task<List<FlightPriceRuleResponseDto>> GetFlightPriceRulesByFlightIdAsync(int flightId);
        Task RemoveFlightPriceRuleAsync(int id);
        Task<FlightPriceRuleResponseDto> UpdateFlightPriceRuleAsync(int id, UpdateFlightPriceRuleDto updateFlightPriceRuleDto);
    }
}