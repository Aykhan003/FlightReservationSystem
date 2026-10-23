using FlightReservationSystem.Business.Dtos.FlightDtos;
using FlightReservationSystem.Entity.Enums;
using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Interfaces
{
    public interface IAircraftService
    {
        Task<bool> AircraftExistsAsync(int id);
        Task<Aircraft> CreateAircraftAsync(Aircraft aircraft);
        Task DeleteAircraftAsync(int id);
        Task<Aircraft?> GetAircraftByIdAsync(int id);
        Task<int> GetAircraftCountAsync(AircraftStatus? status = null);
        Task<List<FlightResponseDto>> GetAircraftFlights(int aircraftId);
        Task<List<Aircraft>> GetAircraftsByStatusAsync(AircraftStatus status);
        Task<List<Aircraft>> GetAllAircraftsAsync();
        Task<Aircraft> UpdateAircraftAsync(Aircraft aircraft);
    }
}