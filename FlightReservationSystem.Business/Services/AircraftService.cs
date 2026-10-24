using AutoMapper;
using FlightReservationSystem.Business.Dtos.AircraftDtos;
using FlightReservationSystem.Business.Dtos.FlightDtos;
using FlightReservationSystem.Business.Interfaces;
using FlightReservationSystem.DataAccess.Interfaces;
using FlightReservationSystem.Entity.Enums;
using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Services;

public class AircraftService : IAircraftService
{
    private readonly IGenericRepository<Aircraft> _genericRepository;
    private readonly IGenericRepository<Flight> _flightRepository;
    private readonly IMapper _mapper;
    public AircraftService(IGenericRepository<Aircraft> genericRepository, IGenericRepository<Flight> flightRepository, IMapper mapper)
    {
        _genericRepository = genericRepository;
        _flightRepository = flightRepository;
        _mapper = mapper;
    }
    public async Task<List<AircraftResponseDto>> GetAllAircraftsAsync()
    {
        var aircrafts = await _genericRepository.GetAllAsync();
        return _mapper.Map<List<AircraftResponseDto>>(aircrafts);
    }
    public async Task<AircraftResponseDto> GetAircraftByIdAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Invalid aircraft ID.");
        }
        var existingAircraft = await _genericRepository.GetByIdAsync(id);
        if (existingAircraft == null)
        {
            throw new KeyNotFoundException($"Aircraft with ID {id} not found.");
        }
        return _mapper.Map<AircraftResponseDto>(existingAircraft);
    }
    public async Task<AircraftResponseDto> CreateAircraftAsync(
    CreateAircraftDto createAircraftDto)
    {
        if (createAircraftDto == null)
        {
            throw new ArgumentNullException(nameof(createAircraftDto), "Aircraft data cannot be null.");
        }
        if (string.IsNullOrWhiteSpace(createAircraftDto.Model) ||
            string.IsNullOrWhiteSpace(createAircraftDto.RegistrationNumber))
        {
            throw new ArgumentException(
                "Aircraft model and registration number cannot be empty.");
        }

        if (createAircraftDto.Capacity <= 0 ||
            createAircraftDto.BusinessClassSeats < 0 ||
            createAircraftDto.EconomyClassSeats < 0)
        {
            throw new ArgumentException(
                "Aircraft capacity and seat counts must be positive.");
        }

        if (createAircraftDto.BusinessClassSeats + createAircraftDto.EconomyClassSeats > createAircraftDto.Capacity)
        {
            throw new ArgumentException(
                "Total seats cannot exceed aircraft capacity.");
        }

        var existingAircraft =
            await _genericRepository.FirstOrDefaultAsync(
                a => a.RegistrationNumber == createAircraftDto.RegistrationNumber);

        if (existingAircraft != null)
        {
            throw new InvalidOperationException(
                "Aircraft with the same registration number already exists.");
        }

        var aircraft = _mapper.Map<Aircraft>(createAircraftDto);

        await _genericRepository.AddAsync(aircraft);
        await _genericRepository.SaveChangesAsync();

        return _mapper.Map<AircraftResponseDto>(aircraft);
    }
    public async Task<AircraftResponseDto> UpdateAircraftAsync(
    int id,
    UpdateAircraftDto updateAircraftDto)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Invalid aircraft ID.");
        }
        var existingAircraft = await _genericRepository.GetByIdAsync(id);
        if (existingAircraft == null)
        {
            throw new KeyNotFoundException(
                $"Aircraft with ID {id} not found.");
        }
        if (string.IsNullOrWhiteSpace(updateAircraftDto.Model))
        {
            throw new ArgumentException(
                "Aircraft model cannot be empty.");
        }
        if (updateAircraftDto.Capacity <= 0 ||
            updateAircraftDto.BusinessClassSeats < 0 ||
            updateAircraftDto.EconomyClassSeats < 0)
        {
            throw new ArgumentException(
                "Aircraft capacity and seat counts must be positive.");
        }
        if (updateAircraftDto.BusinessClassSeats + updateAircraftDto.EconomyClassSeats > updateAircraftDto.Capacity)
        {
            throw new ArgumentException(
                "Total seats cannot exceed aircraft capacity.");
        }
        if (!Enum.IsDefined(typeof(AircraftStatus), updateAircraftDto.Status))
        {
            throw new ArgumentException("Invalid aircraft status.");
        }
        _mapper.Map(updateAircraftDto, existingAircraft);

        await _genericRepository.UpdateAsync(existingAircraft);
        await _genericRepository.SaveChangesAsync();

        return _mapper.Map<AircraftResponseDto>(existingAircraft);
    }
    public async Task DeleteAircraftAsync(int id)
    {
        var existingAircraft = await _genericRepository.GetByIdAsync(id);
        if (existingAircraft == null)
        {
            throw new KeyNotFoundException($"Aircraft with ID {id} not found.");
        }
        await _genericRepository.DeleteAsync(existingAircraft);
        await _genericRepository.SaveChangesAsync();
    }
    public async Task<List<AircraftResponseDto>> GetAircraftsByStatusAsync(AircraftStatus status)
    {
        if (!Enum.IsDefined(typeof(AircraftStatus), status))
        {
            throw new ArgumentException("Invalid aircraft status.");
        }
        var aircrafts = await _genericRepository.GetAllFilteredAsync(a => a.Status == status);
        return _mapper.Map<List<AircraftResponseDto>>(aircrafts);
    }
    public async Task<bool> AircraftExistsAsync(int id)
    {
        return await _genericRepository.ExistsAsync(id);
    }
    public async Task<int> GetAircraftCountAsync(AircraftStatus? status = null)
    {
        if (status.HasValue && !Enum.IsDefined(typeof(AircraftStatus), status.Value))
        {
            throw new ArgumentException("Invalid aircraft status.");
        }

        if (status.HasValue)
        {
            return await _genericRepository.CountAsync(a => a.Status == status.Value);
        }
        return await _genericRepository.CountAsync();
    }

    public async Task<List<FlightResponseDto>> GetAircraftFlights(
        int aircraftId)
    {
        var aircraft = await _genericRepository.GetByIdAsync(aircraftId);
        {
            if (aircraft == null)
                throw new KeyNotFoundException(
                    $"Aircraft with ID {aircraftId} not found.");
        }
        var flights = await _flightRepository.GetAllFilteredAsync(
            f => f.AircraftId == aircraftId,
            includeProperties: "Aircraft,DepartureAirport,ArrivalAirport");

        return _mapper.Map<List<FlightResponseDto>>(flights);
    }
}
