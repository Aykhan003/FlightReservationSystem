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
    public AircraftService(IGenericRepository<Aircraft> genericRepository, IGenericRepository<Flight> flightRepository)
    {
        _genericRepository = genericRepository;
        _flightRepository = flightRepository;
    }
    public async Task<List<Aircraft>> GetAllAircraftsAsync()
    {
        return await _genericRepository.GetAllAsync();
    }
    public async Task<Aircraft?> GetAircraftByIdAsync(int id)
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
        return existingAircraft;
    }
    public async Task<Aircraft> CreateAircraftAsync(Aircraft aircraft)
    {
        var existingAircraft = await _genericRepository.GetByIdAsync(aircraft.Id);
        if (existingAircraft != null)
        {
            throw new InvalidOperationException("Aircraft with the same ID already exists.");
        }
        if (string.IsNullOrWhiteSpace(aircraft.Model) || string.IsNullOrWhiteSpace(aircraft.RegistrationNumber))
        {
            throw new ArgumentException("Aircraft model and registration number cannot be empty.");
        }
        if (aircraft.Capacity <= 0 || aircraft.BusinessClassSeats < 0 || aircraft.EconomyClassSeats < 0)
        {
            throw new ArgumentException("Aircraft capacity and seat counts must be positive.");
        }
        if (aircraft.BusinessClassSeats + aircraft.EconomyClassSeats > aircraft.Capacity)
        {
            throw new ArgumentException("Total seats cannot exceed aircraft capacity.");
        }
        if (!Enum.IsDefined(typeof(AircraftStatus), aircraft.Status))
        {
            throw new ArgumentException("Invalid aircraft status.");
        }
        await _genericRepository.AddAsync(aircraft);
        await _genericRepository.SaveChangesAsync();
        return aircraft;
    }
    public async Task<Aircraft> UpdateAircraftAsync(Aircraft aircraft)
    {
        var existingAircraft = await _genericRepository.GetByIdAsync(aircraft.Id);
        if (existingAircraft == null)
        {
            throw new KeyNotFoundException($"Aircraft with ID {aircraft.Id} not found.");
        }
        if (string.IsNullOrWhiteSpace(aircraft.Model) || string.IsNullOrWhiteSpace(aircraft.RegistrationNumber))
        {
            throw new ArgumentException("Aircraft model and registration number cannot be empty.");
        }
        if (aircraft.Capacity <= 0 || aircraft.BusinessClassSeats < 0 || aircraft.EconomyClassSeats < 0)
        {
            throw new ArgumentException("Aircraft capacity and seat counts must be positive.");
        }
        if (aircraft.BusinessClassSeats + aircraft.EconomyClassSeats > aircraft.Capacity)
        {
            throw new ArgumentException("Total seats cannot exceed aircraft capacity.");
        }
        if (!Enum.IsDefined(typeof(AircraftStatus), aircraft.Status))
        {
            throw new ArgumentException("Invalid aircraft status.");
        }
        var aircraftWithSameRegistration = await _genericRepository.FirstOrDefaultAsync(a => a.RegistrationNumber == aircraft.RegistrationNumber && a.Id != aircraft.Id);
        if (aircraftWithSameRegistration != null)
        {
            throw new InvalidOperationException("Another aircraft with the same registration number already exists.");
        }
        var updatedAircraft = new Aircraft //automapper istifade etmeliyem
        {
            Id = existingAircraft.Id,
            Model = aircraft.Model,
            RegistrationNumber = aircraft.RegistrationNumber,
            Capacity = aircraft.Capacity,
            BusinessClassSeats = aircraft.BusinessClassSeats,
            EconomyClassSeats = aircraft.EconomyClassSeats,
            Status = aircraft.Status,
            CreatedDate = existingAircraft.CreatedDate,
            UpdatedDate = DateTime.UtcNow
        };
        await _genericRepository.UpdateAsync(updatedAircraft);
        await _genericRepository.SaveChangesAsync();
        return updatedAircraft;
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
    public async Task<List<Aircraft>> GetAircraftsByStatusAsync(AircraftStatus status)
    {
        if (!Enum.IsDefined(typeof(AircraftStatus), status))
        {
            throw new ArgumentException("Invalid aircraft status.");
        }
        return await _genericRepository.GetAllFilteredAsync(a => a.Status == status);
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

        return flights.Select(f => new FlightResponseDto
        {
            Id = f.Id,
            FlightNumber = f.FlightNumber,
            AircraftModel = f.Aircraft.Model,
            DepartureAirport = f.DepartureAirport.Name,
            ArrivalAirport = f.ArrivalAirport.Name,
            DepartureTime = f.DepartureTime,
            ArrivalTime = f.ArrivalTime
        }).ToList();
    }
}
