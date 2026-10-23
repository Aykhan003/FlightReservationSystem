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

    public async Task<List<Airport>> GetAllAirportsAsync()
    {
        return await _genericRepository.GetAllAsync();
    }

    public async Task<Airport?> GetAirportByIdAsync(int id)
    {
        var existingAirport = await _genericRepository.GetByIdAsync(id);
        if (existingAirport == null)
        {
            throw new KeyNotFoundException($"Airport with ID {id} not found.");
        }
        return existingAirport;
    }

    public async Task<Airport> CreateAirportAsync(Airport airport)
    {
        var existingAirport = await _genericRepository.GetByIdAsync(airport.Id);
        if (existingAirport != null)
        {
            throw new InvalidOperationException("Airport with the same ID already exists.");
        }
        if (string.IsNullOrWhiteSpace(airport.Name) || string.IsNullOrWhiteSpace(airport.Code) || string.IsNullOrWhiteSpace(airport.City) || string.IsNullOrWhiteSpace(airport.Country))
        {
            throw new ArgumentException("Airport name, code, city, and country cannot be empty.");
        }
        if (airport.Code.Length != 5)
        {
            throw new ArgumentException("Airport code must be exactly 5 characters long.");
        }
        if (await _genericRepository.AnyAsync(a => a.Code == airport.Code))
        {
            throw new InvalidOperationException($"Airport with code {airport.Code} already exists.");
        }
        await _genericRepository.AddAsync(airport);
        await _genericRepository.SaveChangesAsync();
        return airport;
    }

    public async Task<Airport> UpdateAirportAsync(Airport airport)
    {
        var existingAirport = await _genericRepository.GetByIdAsync(airport.Id);
        if (existingAirport == null)
        {
            throw new KeyNotFoundException($"Airport with ID {airport.Id} not found.");
        }
        if (string.IsNullOrWhiteSpace(airport.Name) || string.IsNullOrWhiteSpace(airport.Code) || string.IsNullOrWhiteSpace(airport.City) || string.IsNullOrWhiteSpace(airport.Country))
        {
            throw new ArgumentException("Airport name, code, city, and country cannot be empty.");
        }
        if (airport.Code.Length != 5)
        {
            throw new ArgumentException("Airport code must be exactly 5 characters long.");
        }
        if (await _genericRepository.AnyAsync(a => a.Code == airport.Code && a.Id != airport.Id))
        {
            throw new InvalidOperationException($"Another airport with code {airport.Code} already exists.");
        }
        existingAirport.Name = airport.Name; //automapper
        existingAirport.Code = airport.Code;
        existingAirport.City = airport.City;
        existingAirport.Country = airport.Country;
        await _genericRepository.UpdateAsync(existingAirport);
        await _genericRepository.SaveChangesAsync();
        return existingAirport;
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

    public async Task<List<Airport>> GetAirportsByCountryAsync(string country)
    {
        return await _genericRepository.GetAllFilteredAsync(a => a.Country == country);
    }

    public async Task<List<Airport>> GetAirportsByCityAsync(string city)
    {
        return await _genericRepository.GetAllFilteredAsync(a => a.City == city);
    }

    public async Task<List<Airport>> GetAirportsByCodeAsync(string code)
    {
        return await _genericRepository.GetAllFilteredAsync(a => a.Code == code);
    }
    public async Task<Airport> SearchAirportsAsync(string searchTerm)
    {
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
        return airport;
    }
}
