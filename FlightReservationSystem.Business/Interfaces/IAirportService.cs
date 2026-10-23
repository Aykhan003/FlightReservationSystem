using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Interfaces
{
    public interface IAirportService
    {
        Task<bool> AirportExistsAsync(int id);
        Task<Airport> CreateAirportAsync(Airport airport);
        Task DeleteAirportAsync(int id);
        Task<Airport?> GetAirportByIdAsync(int id);
        Task<List<Airport>> GetAirportsByCityAsync(string city);
        Task<List<Airport>> GetAirportsByCodeAsync(string code);
        Task<List<Airport>> GetAirportsByCountryAsync(string country);
        Task<List<Airport>> GetAllAirportsAsync();
        Task<Airport> SearchAirportsAsync(string searchTerm);
        Task<Airport> UpdateAirportAsync(Airport airport);
    }
}