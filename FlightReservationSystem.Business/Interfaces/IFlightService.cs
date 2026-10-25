using FlightReservationSystem.Business.Dtos.FlightDtos;
using FlightReservationSystem.Business.Dtos.ForAllDtos;
using FlightReservationSystem.Entity.Enums;
using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Interfaces
{
    public interface IFlightService
    {
        Task<FlightResponseDto> CancelFlightAsync(int id);
        Task<FlightResponseDto> CreateFlightAsync(CreateFlightDto createFlightDto);
        Task DeleteFlightAsync(int id);
        Task<List<FlightResponseDto>> GetAllFlightsAsync();
        Task<PagedResultDto<FlightResponseDto>> GetFlightsPagedAsync(int pageNumber, int pageSize);
        Task<List<AvailableFlightResponseDto>> GetAvailableFlightsAsync(DateTime startDate, DateTime endDate);
        Task<List<AvailableFlightResponseDto>> GetAvailableSeatsAsync(int flightId);
        Task<FlightResponseDto> GetFlightByFlightNumberAsync(string flightNumber);
        Task<FlightResponseDto> GetFlightByIdAsync(int id);
        Task<List<FlightResponseDto>> GetFlightsByAircraftIdAsync(int aircraftId);
        Task<List<FlightResponseDto>> GetFlightsByDateIntervalAsync(DateTime startDate, DateTime endDate);
        Task<List<FlightResponseDto>> GetFlightsByStatus(FlightStatus status);
        Task<List<FlightResponseDto>> GetFlightsByStatusAsync(FlightStatus status);
        Task<List<AvailableFlightResponseDto>> SearchFlights(FlightSearchDto searchDto);
        Task<FlightResponseDto> UpdateFlightAsync(int id, UpdateFlightDto updateFlightDto);
    }
}