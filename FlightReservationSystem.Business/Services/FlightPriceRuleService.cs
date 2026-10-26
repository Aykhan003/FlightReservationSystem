using FlightReservationSystem.Business.Exceptions;
using FlightReservationSystem.Business.Exceptions.FlightExceptions;
using FlightReservationSystem.Business.Exceptions.FlightPriceRuleExceptions;

namespace FlightReservationSystem.Business.Services;

public class FlightPriceRuleService : IFlightPriceRuleService
{
    private readonly IGenericRepository<FlightPriceRule> _flightPriceRuleRepository;
    private readonly IGenericRepository<Flight> _flightRepository;
    private readonly IMapper _mapper;
    public FlightPriceRuleService(IGenericRepository<FlightPriceRule> flightPriceRuleRepository, IGenericRepository<Flight> flightRepository, IMapper mapper)
    {
        _flightPriceRuleRepository = flightPriceRuleRepository;
        _flightRepository = flightRepository;
        _mapper = mapper;
    }

    public async Task<List<FlightPriceRuleResponseDto>> GetAllFlightPriceRulesAsync()
    {
        var flightPriceRules = await _flightPriceRuleRepository.GetAllAsync();
        return _mapper.Map<List<FlightPriceRuleResponseDto>>(flightPriceRules);
    }
    public async Task<FlightPriceRuleResponseDto> GetFlightPriceRuleByIdAsync(int id)
    {
        if (id <= 0)
        {
            throw new InvalidFlightPriceRuleIdException("Invalid flight price rule ID.");
        }
        var existingRule = await _flightPriceRuleRepository.GetByIdAsync(id);
        if (existingRule == null)
        {
            throw new NotFoundException($"Flight price rule with ID {id} not found.");
        }
        return _mapper.Map<FlightPriceRuleResponseDto>(existingRule);
    }
    public async Task<FlightPriceRuleResponseDto> AddFlightPriceRuleAsync(CreateFlightPriceRuleDto createFlightPriceRuleDto)
    {
        if (createFlightPriceRuleDto == null)
        {
            throw new ArgumentNullException(nameof(createFlightPriceRuleDto), "Flight price rule data cannot be null.");
        }
        if (createFlightPriceRuleDto.FlightId <= 0)
        {
            throw new InvalidFlightPriceRuleIdException("Invalid flight ID.");
        }
        var flight = await _flightRepository.GetByIdAsync(createFlightPriceRuleDto.FlightId);
        if (flight == null)
        {
            throw new NotFoundException($"Flight with ID {createFlightPriceRuleDto.FlightId} not found.");
        }
        if (createFlightPriceRuleDto.AvailableSeatLimit <= 0)
        {
            throw new MustBeAPositiveException("Available seat limit must be a positive value.");
        }
        if (createFlightPriceRuleDto.BasePrice <= 0)
        {
            throw new MustBeAPositiveException("Base price must be a positive value.");
        }
        if (createFlightPriceRuleDto.DiscountPercentage < 0 || createFlightPriceRuleDto.DiscountPercentage > 100)
        {
            throw new MustBeaBetweenException("Discount percentage must be between 0 and 100.");
        }
        if (ClassType.Economy != createFlightPriceRuleDto.ClassType && ClassType.Business != createFlightPriceRuleDto.ClassType)
        {
            throw new InvalidClassTypeException("Invalid class type.");
        }
        var flightPriceRule = _mapper.Map<FlightPriceRule>(createFlightPriceRuleDto);
        await _flightPriceRuleRepository.AddAsync(flightPriceRule);
        await _flightPriceRuleRepository.SaveChangesAsync();
        return _mapper.Map<FlightPriceRuleResponseDto>(flightPriceRule);
    }
    public async Task<FlightPriceRuleResponseDto> UpdateFlightPriceRuleAsync(int id, UpdateFlightPriceRuleDto updateFlightPriceRuleDto)
    {
        if (id <= 0)
        {
            throw new InvalidFlightPriceRuleIdException("Invalid flight price rule ID.");
        }
        if (updateFlightPriceRuleDto == null)
        {
            throw new ArgumentNullException(nameof(updateFlightPriceRuleDto), "Flight price rule data cannot be null.");
        }
        var existingRule = await _flightPriceRuleRepository.GetByIdAsync(id);
        if (existingRule == null)
        {
            throw new NotFoundException($"Flight price rule with ID {id} not found.");
        }
        if (updateFlightPriceRuleDto.AvailableSeatLimit <= 0)
        {
            throw new MustBeAPositiveException("Available seat limit must be a positive value.");
        }
        if (updateFlightPriceRuleDto.BasePrice <= 0)
        {
            throw new MustBeAPositiveException("Base price must be a positive value.");
        }
        if (updateFlightPriceRuleDto.DiscountPercentage < 0 || updateFlightPriceRuleDto.DiscountPercentage > 100)
        {
            throw new MustBeaBetweenException("Discount percentage must be between 0 and 100.");
        }
        _mapper.Map(updateFlightPriceRuleDto, existingRule);
        await _flightPriceRuleRepository.UpdateAsync(existingRule);
        await _flightPriceRuleRepository.SaveChangesAsync();
        return _mapper.Map<FlightPriceRuleResponseDto>(existingRule);
    }
    public async Task RemoveFlightPriceRuleAsync(int id)
    {
        if (id <= 0)
        {
            throw new InvalidFlightPriceRuleIdException("Invalid flight price rule ID.");
        }
        var existingRule = await _flightPriceRuleRepository.GetByIdAsync(id);
        if (existingRule == null)
        {
            throw new NotFoundException($"Flight price rule with ID {id} not found.");
        }
        var flight = await _flightRepository.GetByIdAsync(existingRule.FlightId);
        if (flight == null)
        {
            throw new NotFoundException($"Flight with ID {existingRule.FlightId} not found.");
        }
        await _flightPriceRuleRepository.DeleteAsync(existingRule);
        await _flightPriceRuleRepository.SaveChangesAsync();
    }
    public async Task<List<FlightPriceRuleResponseDto>> GetFlightPriceRulesByFlightIdAsync(int flightId)
    {
        if (flightId <= 0)
        {
            throw new InvalidIdException("Invalid flight ID.");
        }
        var flight = await _flightRepository.GetByIdAsync(flightId);
        if (flight == null)
        {
            throw new NotFoundException($"Flight with ID {flightId} not found.");
        }
        return _mapper.Map<List<FlightPriceRuleResponseDto>>(await _flightPriceRuleRepository.FindAsync(r => r.FlightId == flightId));
    }
}
