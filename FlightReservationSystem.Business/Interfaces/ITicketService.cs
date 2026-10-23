using FlightReservationSystem.Entity;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Business.Interfaces
{
    public interface ITicketService
    {
        Task<Ticket> BookTicketAsync(Ticket ticket);
        Task<Ticket> CancelTicketAsync(int ticketId);
        Task<List<Ticket>> GetAllTicketsAsync();
        Task<Ticket> GetTicketByIdAsync(int id);
        Task<List<Ticket>> GetTicketsByFlightId(int flightId);
        Task<List<Ticket>> GetTicketsByReservationId(int reservationId);
        Task<List<Ticket>> GetTicketsByStatus(TicketStatus status);
        Task<bool> ValidateSeatAvailabilityAsync(int reservationId, string seatNumber);
    }
}