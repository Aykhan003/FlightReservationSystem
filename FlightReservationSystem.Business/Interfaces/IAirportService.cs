using FlightReservationSystem.Business.Dtos.AirportDtos;
using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Interfaces
{
    public interface IAirportService
    {
        Task<bool> AirportExistsAsync(int id);
        Task<AirportResponseDto> CreateAirportAsync(CreateAirportDto createAirportDto);
        Task DeleteAirportAsync(int id);
        Task<AirportResponseDto> GetAirportByIdAsync(int id);
        Task<List<AirportResponseDto>> GetAirportsByCityAsync(string city);
        Task<List<AirportResponseDto>> GetAirportsByCodeAsync(string code);
        Task<List<AirportResponseDto>> GetAirportsByCountryAsync(string country);
        Task<List<AirportResponseDto>> GetAllAirportsAsync();
        Task<AirportResponseDto> SearchAirportsAsync(string searchTerm);
        Task<AirportResponseDto> UpdateAirportAsync(int id, UpdateAirportDto updateAirportDto);
    }
}