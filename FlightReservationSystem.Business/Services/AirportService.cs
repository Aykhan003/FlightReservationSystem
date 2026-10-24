using AutoMapper;
using FlightReservationSystem.Business.Dtos.AirportDtos;
using FlightReservationSystem.Business.Interfaces;
using FlightReservationSystem.DataAccess.Interfaces;
using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Services;

public class AirportService : IAirportService
{
    private readonly IGenericRepository<Airport> _genericRepository;
    private readonly IMapper _mapper;
    public AirportService(IGenericRepository<Airport> genericRepository, IMapper mapper)
    {
        _genericRepository = genericRepository;
        _mapper = mapper;
    }

    public async Task<List<AirportResponseDto>> GetAllAirportsAsync()
    {
        var airports = await _genericRepository.GetAllAsync();
        return _mapper.Map<List<AirportResponseDto>>(airports);
    }

    public async Task<AirportResponseDto> GetAirportByIdAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Invalid airport ID.");
        }
        var existingAirport = await _genericRepository.GetByIdAsync(id);
        if (existingAirport == null)
        {
            throw new KeyNotFoundException($"Airport with ID {id} not found.");
        }
        return _mapper.Map<AirportResponseDto>(existingAirport);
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
        var airport = _mapper.Map<Airport>(createAirportDto);
        await _genericRepository.AddAsync(airport);
        await _genericRepository.SaveChangesAsync();
        return _mapper.Map<AirportResponseDto>(airport);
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
        _mapper.Map(updateAirportDto, existingAirport);
        await _genericRepository.UpdateAsync(existingAirport);
        await _genericRepository.SaveChangesAsync();
        return _mapper.Map<AirportResponseDto>(existingAirport);
    }

    public async Task DeleteAirportAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Invalid airport ID.");
        }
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
        if (id <= 0)
        {
            throw new ArgumentException("Invalid airport ID.");
        }
        return await _genericRepository.ExistsAsync(id);
    }

    public async Task<List<AirportResponseDto>> GetAirportsByCountryAsync(string country)
    {
        if (string.IsNullOrWhiteSpace(country))
        {
            throw new ArgumentException("Country cannot be empty.");
        }
        var airports = await _genericRepository.GetAllFilteredAsync(a => a.Country == country);
        return _mapper.Map<List<AirportResponseDto>>(airports);
    }

    public async Task<List<AirportResponseDto>> GetAirportsByCityAsync(string city)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            throw new ArgumentException("City cannot be empty.");
        }
        var airports = await _genericRepository.GetAllFilteredAsync(a => a.City == city);
        return _mapper.Map<List<AirportResponseDto>>(airports);
    }

    public async Task<List<AirportResponseDto>> GetAirportsByCodeAsync(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Code cannot be empty.");
        }
        var airports = await _genericRepository.GetAllFilteredAsync(a => a.Code == code);
        return _mapper.Map<List<AirportResponseDto>>(airports);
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
        return _mapper.Map<AirportResponseDto>(airport);
    }
}
