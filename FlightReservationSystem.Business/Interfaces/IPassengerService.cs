using FlightReservationSystem.Business.Dtos.PassengerDtos;
using FlightReservationSystem.Business.Dtos.ReservationDtos;
using FlightReservationSystem.Business.Dtos.TicketDtos;
using FlightReservationSystem.Entity;
using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Interfaces
{
    public interface IPassengerService
    {
        Task<PassengerResponseDto> CreatePassengerAsync(CreatePassengerDto createPassengerDto);
        Task DeletePassengerAsync(int id);
        Task<List<PassengerResponseDto>> GetAllPassengersAsync();
        Task<PassengerResponseDto> GetPassengerByIdAsync(int id);
        Task<PassengerResponseDto> GetPassengerByPassportNumberAsync(string passportNumber);
        Task<List<ReservationResponseDto>> GetPassengerReservationsAsync(int passengerId);
        Task<List<TicketResponseDto>> GetPassengerTicketsAsync(int passengerId);
        Task<List<PassengerResponseDto>> SearchPassengersAsync(string searchTerm);
        Task<PassengerResponseDto> UpdatePassengerAsync(int id, UpdatePassengerDto updatePassengerDto);
    }
}