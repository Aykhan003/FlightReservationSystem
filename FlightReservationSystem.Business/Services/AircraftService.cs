using FlightReservationSystem.DataAccess.Interfaces;
using FlightReservationSystem.Entity.Enums;
using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Services;

public class AircraftService
{
    private readonly IGenericRepository<Aircraft> _genericRepository;
    public AircraftService(IGenericRepository<Aircraft> genericRepository)
    {
        _genericRepository = genericRepository;
    }
    public async Task<List<Aircraft>> GetAllAircraftsAsync()
    {
        return await _genericRepository.GetAllAsync();
    }
    public async Task<Aircraft?> GetAircraftByIdAsync(int id)
    {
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
        return await _genericRepository.AddAsync(aircraft);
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
        var updatedAircraft = new Aircraft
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
}
