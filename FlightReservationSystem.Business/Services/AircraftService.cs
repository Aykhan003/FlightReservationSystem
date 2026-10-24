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
    public AircraftService(IGenericRepository<Aircraft> genericRepository, IGenericRepository<Flight> flightRepository)
    {
        _genericRepository = genericRepository;
        _flightRepository = flightRepository;
    }
    public async Task<List<AircraftResponseDto>> GetAllAircraftsAsync()
    {
        var aircrafts = await _genericRepository.GetAllAsync();
        return aircrafts.Select(a => new AircraftResponseDto
        {
            Id = a.Id,
            Model = a.Model,
            RegistrationNumber = a.RegistrationNumber,
            Capacity = a.Capacity,
            BusinessClassSeats = a.BusinessClassSeats,
            EconomyClassSeats = a.EconomyClassSeats,
            Status = a.Status
        }).ToList();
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
        return new AircraftResponseDto
        {
            Id = existingAircraft.Id,
            Model = existingAircraft.Model,
            RegistrationNumber = existingAircraft.RegistrationNumber,
            Capacity = existingAircraft.Capacity,
            BusinessClassSeats = existingAircraft.BusinessClassSeats,
            EconomyClassSeats = existingAircraft.EconomyClassSeats,
            Status = existingAircraft.Status
        };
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

        var aircraft = new Aircraft
        {
            Model = createAircraftDto.Model,
            RegistrationNumber = createAircraftDto.RegistrationNumber,
            Capacity = createAircraftDto.Capacity,
            BusinessClassSeats = createAircraftDto.BusinessClassSeats,
            EconomyClassSeats = createAircraftDto.EconomyClassSeats,
            Status = AircraftStatus.Active,
            CreatedDate = DateTime.UtcNow
        };

        await _genericRepository.AddAsync(aircraft);
        await _genericRepository.SaveChangesAsync();

        return new AircraftResponseDto
        {
            Id = aircraft.Id,
            Model = aircraft.Model,
            RegistrationNumber = aircraft.RegistrationNumber,
            Capacity = aircraft.Capacity,
            BusinessClassSeats = aircraft.BusinessClassSeats,
            EconomyClassSeats = aircraft.EconomyClassSeats,
            Status = aircraft.Status
        };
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
        existingAircraft.Model = updateAircraftDto.Model;
        existingAircraft.Capacity = updateAircraftDto.Capacity;
        existingAircraft.BusinessClassSeats = updateAircraftDto.BusinessClassSeats;
        existingAircraft.EconomyClassSeats = updateAircraftDto.EconomyClassSeats;
        existingAircraft.Status = updateAircraftDto.Status;
        existingAircraft.UpdatedDate = DateTime.UtcNow;

        await _genericRepository.UpdateAsync(existingAircraft);
        await _genericRepository.SaveChangesAsync();

        return new AircraftResponseDto
        {
            Id = existingAircraft.Id,
            Model = existingAircraft.Model,
            RegistrationNumber = existingAircraft.RegistrationNumber,
            Capacity = existingAircraft.Capacity,
            BusinessClassSeats = existingAircraft.BusinessClassSeats,
            EconomyClassSeats = existingAircraft.EconomyClassSeats,
            Status = existingAircraft.Status
        };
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
        return aircrafts.Select(a => new AircraftResponseDto
        {
            Id = a.Id,
            Model = a.Model,
            RegistrationNumber = a.RegistrationNumber,
            Capacity = a.Capacity,
            BusinessClassSeats = a.BusinessClassSeats,
            EconomyClassSeats = a.EconomyClassSeats,
            Status = a.Status
        }).ToList();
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
