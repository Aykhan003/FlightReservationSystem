using FlightReservationSystem.Entity;
using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Interfaces
{
    public interface IPassengerService
    {
        Task<Passenger> CreatePassengerAsync(Passenger passenger);
        Task DeletePassengerAsync(int id);
        Task<List<Passenger>> GetAllPassengersAsync();
        Task<Passenger?> GetPassengerByIdAsync(int id);
        Task<Passenger> GetPassengerByPassportNumberAsync(string passportNumber);
        Task<List<Reservation>> GetPassengerReservationsAsync(int passengerId);
        Task<List<Ticket>> GetPassengerTicketsAsync(int passengerId);
        Task<List<Passenger>> SearchPassengersAsync(string searchTerm);
        Task<Passenger> UpdatePassengerAsync(Passenger passenger);
    }
}