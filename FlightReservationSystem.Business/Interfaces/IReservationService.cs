using FlightReservationSystem.Entity.Enums;
using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Interfaces
{
    public interface IReservationService
    {
        Task<Reservation> CancelReservationAsync(int reservationId, string cancelReason);
        Task<Reservation> ConfirmReservationAsync(int reservationId);
        Task<Reservation> CreateReservationAsync(Reservation reservation);
        Task DeleteReservationAsync(int id);
        Task<Reservation> ExpireReservationAsync(int reservationId);
        Task<List<Reservation>> GetAllReservationsAsync();
        Task<Reservation> GetReservationByCodeAsync(string reservationCode);
        Task<Reservation?> GetReservationByIdAsync(int id);
        Task<List<Reservation>> GetReservationsByDateIntervalAsync(DateTime startDate, DateTime endDate);
        Task<List<Reservation>> GetReservationsByFlightIdAsync(int flightId);
        Task<List<Reservation>> GetReservationsByPassengerIdAsync(int passengerId);
        Task<List<Reservation>> GetReservationsByStatusAsync(ReservationStatus status);
        Task<Reservation> UpdateReservationAsync(Reservation reservation);
    }
}