using FlightReservationSystem.DataAccess.Interfaces;
using FlightReservationSystem.Entity.Models;
using FlightReservationSystem.Entity.Enums;
using FlightReservationSystem.Business.Interfaces;
namespace FlightReservationSystem.Business.Services;

public class FlightPriceRuleService : IFlightPriceRuleService
{
    private readonly IGenericRepository<FlightPriceRule> _flightPriceRuleRepository;
    private readonly IGenericRepository<Flight> _flightRepository;
    public FlightPriceRuleService(IGenericRepository<FlightPriceRule> flightPriceRuleRepository, IGenericRepository<Flight> flightRepository)
    {
        _flightPriceRuleRepository = flightPriceRuleRepository;
        _flightRepository = flightRepository;
    }

    public async Task<List<FlightPriceRule>> GetAllFlightPriceRulesAsync()
    {
        return await _flightPriceRuleRepository.GetAllAsync();
    }
    public async Task<FlightPriceRule> GetFlightPriceRuleByIdAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Invalid flight price rule ID.");
        }
        var existingRule = await _flightPriceRuleRepository.GetByIdAsync(id);
        if (existingRule == null)
        {
            throw new KeyNotFoundException($"Flight price rule with ID {id} not found.");
        }
        return existingRule;
    }
    public async Task<FlightPriceRule> AddFlightPriceRuleAsync(FlightPriceRule flightPriceRule)
    {
        var flight = await _flightRepository.GetByIdAsync(flightPriceRule.FlightId);
        if (flight == null)
        {
            throw new KeyNotFoundException($"Flight with ID {flightPriceRule.FlightId} not found.");
        }
        if (flightPriceRule.AvailableSeatLimit <= 0)
        {
            throw new ArgumentException("Available seat limit must be a positive value.");
        }
        if (flightPriceRule.BasePrice <= 0)
        {
            throw new ArgumentException("Base price must be a positive value.");
        }
        if (flightPriceRule.DiscountPercentage < 0 || flightPriceRule.DiscountPercentage > 100)
        {
            throw new ArgumentException("Discount percentage must be between 0 and 100.");
        }
        if (ClassType.Economy != flightPriceRule.ClassType && ClassType.Business != flightPriceRule.ClassType)
        {
            throw new ArgumentException("Invalid class type.");
        }
        await _flightPriceRuleRepository.AddAsync(flightPriceRule);
        await _flightPriceRuleRepository.SaveChangesAsync();
        return flightPriceRule;
    }
    public async Task<FlightPriceRule> UpdateFlightPriceRuleAsync(FlightPriceRule flightPriceRule)
    {
        var existingRule = await _flightPriceRuleRepository.GetByIdAsync(flightPriceRule.Id);
        if (existingRule == null)
        {
            throw new KeyNotFoundException($"Flight price rule with ID {flightPriceRule.Id} not found.");
        }
        if (flightPriceRule.AvailableSeatLimit <= 0)
        {
            throw new ArgumentException("Available seat limit must be a positive value.");
        }
        if (flightPriceRule.BasePrice <= 0)
        {
            throw new ArgumentException("Base price must be a positive value.");
        }
        if (flightPriceRule.DiscountPercentage < 0 || flightPriceRule.DiscountPercentage > 100)
        {
            throw new ArgumentException("Discount percentage must be between 0 and 100.");
        }
        if (ClassType.Economy != flightPriceRule.ClassType && ClassType.Business != flightPriceRule.ClassType)
        {
            throw new ArgumentException("Invalid class type.");
        }
        existingRule.BasePrice = flightPriceRule.BasePrice;
        existingRule.AvailableSeatLimit = flightPriceRule.AvailableSeatLimit;
        existingRule.DiscountPercentage = flightPriceRule.DiscountPercentage;
        existingRule.ClassType = flightPriceRule.ClassType;
        await _flightPriceRuleRepository.UpdateAsync(existingRule);
        await _flightPriceRuleRepository.SaveChangesAsync();
        return existingRule;
    }
    public async Task RemoveFlightPriceRuleAsync(int id)
    {
        var existingRule = await _flightPriceRuleRepository.GetByIdAsync(id);
        if (existingRule == null)
        {
            throw new KeyNotFoundException($"Flight price rule with ID {id} not found.");
        }
        var flight = await _flightRepository.GetByIdAsync(existingRule.FlightId);
        if (flight == null)
        {
            throw new KeyNotFoundException($"Flight with ID {existingRule.FlightId} not found.");
        }
        await _flightPriceRuleRepository.DeleteAsync(existingRule);
        await _flightPriceRuleRepository.SaveChangesAsync();
    }
    public async Task<List<FlightPriceRule>> GetFlightPriceRulesByFlightIdAsync(int flightId)
    {
        var flight = await _flightRepository.GetByIdAsync(flightId);
        if (flight == null)
        {
            throw new KeyNotFoundException($"Flight with ID {flightId} not found.");
        }
        return await _flightPriceRuleRepository.GetAllFilteredAsync(r => r.FlightId == flightId);
    }
}
