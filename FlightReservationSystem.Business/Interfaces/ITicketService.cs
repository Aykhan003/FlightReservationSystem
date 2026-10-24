using FlightReservationSystem.Business.Dtos.TicketDtos;
using FlightReservationSystem.Entity;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Business.Interfaces
{
    public interface ITicketService
    {
        Task<TicketResponseDto> BookTicketAsync(BookTicketDto bookTicketDto);
        Task<TicketResponseDto> CancelTicketAsync(int ticketId, CancelTicketDto cancelTicketDto);
        Task<List<TicketResponseDto>> GetAllTicketsAsync();
        Task<TicketResponseDto> GetTicketByIdAsync(int id);
        Task<List<TicketResponseDto>> GetTicketsByFlightId(int flightId);
        Task<List<TicketResponseDto>> GetTicketsByReservationId(int reservationId);
        Task<List<TicketResponseDto>> GetTicketsByStatus(TicketStatus status);
        Task<bool> ValidateSeatAvailabilityAsync(int reservationId, string seatNumber);
    }
}