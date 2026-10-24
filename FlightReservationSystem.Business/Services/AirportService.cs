using FlightReservationSystem.Business.Dtos.AirportDtos;
using FlightReservationSystem.Business.Interfaces;
using FlightReservationSystem.DataAccess.Interfaces;
using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Services;

public class AirportService : IAirportService
{
    private readonly IGenericRepository<Airport> _genericRepository;
    public AirportService(IGenericRepository<Airport> genericRepository)
    {
        _genericRepository = genericRepository;
    }

    public async Task<List<AirportResponseDto>> GetAllAirportsAsync()
    {
        var airports = await _genericRepository.GetAllAsync();
        return airports.Select(a => new AirportResponseDto
        {
            Id = a.Id,
            Name = a.Name,
            Code = a.Code,
            City = a.City,
            Country = a.Country
        }).ToList();
    }

    public async Task<AirportResponseDto> GetAirportByIdAsync(int id)
    {
        var existingAirport = await _genericRepository.GetByIdAsync(id);
        if (existingAirport == null)
        {
            throw new KeyNotFoundException($"Airport with ID {id} not found.");
        }
        return new AirportResponseDto
        {
            Id = existingAirport.Id,
            Name = existingAirport.Name,
            Code = existingAirport.Code,
            City = existingAirport.City,
            Country = existingAirport.Country
        };
    }

    public async Task<AirportResponseDto> CreateAirportAsync(CreateAirportDto createAirportDto)
    {
        if (createAirportDto == null)
        {
            throw new ArgumentNullException(nameof(createAirportDto), "Airport data cannot be null.");
        }
        if (string.IsNullOrWhiteSpace(createAirportDto.Name) || string.IsNullOrWhiteSpace(createAirportDto.Code) || string.IsNullOrWhiteSpace(createAirportDto.City) || string.IsNullOrWhiteSpace(createAirportDto.Country))
        {
            throw new ArgumentException("Airport name, code, city, and country cannot be empty.");
        }
        if (createAirportDto.Code.Length != 5)
        {
            throw new ArgumentException("Airport code must be exactly 5 characters long.");
        }
        if (await _genericRepository.AnyAsync(a => a.Code == createAirportDto.Code))
        {
            throw new InvalidOperationException($"Airport with code {createAirportDto.Code} already exists.");
        }
        var airport = new Airport
        {
            Name = createAirportDto.Name,
            Code = createAirportDto.Code,
            City = createAirportDto.City,
            Country = createAirportDto.Country
        };
        await _genericRepository.AddAsync(airport);
        await _genericRepository.SaveChangesAsync();
        return new AirportResponseDto
        {
            Id = airport.Id,
            Name = airport.Name,
            Code = airport.Code,
            City = airport.City,
            Country = airport.Country
        };
    }

    public async Task<AirportResponseDto> UpdateAirportAsync(int id, UpdateAirportDto updateAirportDto)
    {
        if (updateAirportDto == null)
        {
            throw new ArgumentNullException(nameof(updateAirportDto), "Airport data cannot be null.");
        }
        if (id <= 0)
        {
            throw new ArgumentException("Invalid airport ID.");
        }
        var existingAirport = await _genericRepository.GetByIdAsync(id);
        if (existingAirport == null)
        {
            throw new KeyNotFoundException($"Airport with ID {id} not found.");
        }
        if (string.IsNullOrWhiteSpace(updateAirportDto.Name) || string.IsNullOrWhiteSpace(updateAirportDto.City) || string.IsNullOrWhiteSpace(updateAirportDto.Country))
        {
            throw new ArgumentException("Airport name, city, and country cannot be empty.");
        }
        existingAirport.Name = updateAirportDto.Name; //automapper
        existingAirport.City = updateAirportDto.City;
        existingAirport.Country = updateAirportDto.Country;
        await _genericRepository.UpdateAsync(existingAirport);
        await _genericRepository.SaveChangesAsync();
        return new AirportResponseDto
        {
            Id = existingAirport.Id,
            Name = existingAirport.Name,
            Code = existingAirport.Code,
            City = existingAirport.City,
            Country = existingAirport.Country
        };
    }

    public async Task DeleteAirportAsync(int id)
    {
        var existingAirport = await _genericRepository.GetByIdAsync(id);
        if (existingAirport == null)
        {
            throw new KeyNotFoundException($"Airport with ID {id} not found.");
        }
        await _genericRepository.DeleteAsync(existingAirport);
        await _genericRepository.SaveChangesAsync();
    }

    public async Task<bool> AirportExistsAsync(int id)
    {
        return await _genericRepository.ExistsAsync(id);
    }

    public async Task<List<AirportResponseDto>> GetAirportsByCountryAsync(string country)
    {
        if (string.IsNullOrWhiteSpace(country))
        {
            throw new ArgumentException("Country cannot be empty.");
        }
        var airports = await _genericRepository.GetAllFilteredAsync(a => a.Country == country);
        return airports.Select(a => new AirportResponseDto
        {
            Id = a.Id,
            Name = a.Name,
            Code = a.Code,
            City = a.City,
            Country = a.Country
        }).ToList();
    }

    public async Task<List<AirportResponseDto>> GetAirportsByCityAsync(string city)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            throw new ArgumentException("City cannot be empty.");
        }
        var airports = await _genericRepository.GetAllFilteredAsync(a => a.City == city);
        return airports.Select(a => new AirportResponseDto
        {
            Id = a.Id,
            Name = a.Name,
            Code = a.Code,
            City = a.City,
            Country = a.Country
        }).ToList();
    }

    public async Task<List<AirportResponseDto>> GetAirportsByCodeAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Code cannot be empty.");
        }
        var airports = await _genericRepository.GetAllFilteredAsync(a => a.Code == code);
        return airports.Select(a => new AirportResponseDto
        {
            Id = a.Id,
            Name = a.Name,
            Code = a.Code,
            City = a.City,
            Country = a.Country
        }).ToList();
    }
    public async Task<AirportResponseDto> SearchAirportsAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            throw new ArgumentException("Search term cannot be empty.");
        }
        var airport = await _genericRepository.GetFirstOrDefaultAsync(a =>
            a.Name.Contains(searchTerm) ||
            a.Code.Contains(searchTerm) ||
            a.City.Contains(searchTerm) ||
            a.Country.Contains(searchTerm));
        if (airport == null)
        {
            throw new KeyNotFoundException($"No airport found matching the search term '{searchTerm}'.");
        }
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            throw new ArgumentException("Search term cannot be empty.");
        }
        return new AirportResponseDto
        {
            Id = airport.Id,
            Name = airport.Name,
            Code = airport.Code,
            City = airport.City,
            Country = airport.Country
        };
    }
}
