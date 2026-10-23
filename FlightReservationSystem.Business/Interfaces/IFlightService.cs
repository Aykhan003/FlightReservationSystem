using FlightReservationSystem.Entity.Enums;
using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Interfaces
{
    public interface IFlightService
    {
        Task<Flight> CancelFlightAsync(int id);
        Task<Flight> CreateFlightAsync(Flight flight);
        Task DeleteFlightAsync(int id);
        Task<List<Flight>> GetAllFlightsAsync();
        Task<List<Flight>> GetAvailableFlightsAsync(DateTime startDate, DateTime endDate);
        Task<List<Flight>> GetAvailableSeatsAsync(int flightId);
        Task<Flight> GetFlightByFlightNumberAsync(string flightNumber);
        Task<Flight?> GetFlightByIdAsync(int id);
        Task<List<Flight>> GetFlightsByAircraftIdAsync(int aircraftId);
        Task<List<Flight>> GetFlightsByDateIntervalAsync(DateTime startDate, DateTime endDate);
        Task<List<Flight>> GetFlightsByStatus(FlightStatus status);
        Task<List<Flight>> GetFlightsByStatusAsync(FlightStatus status);
        Task<Flight> SearchFlights(string flightNumber, int departureAirportId, int arrivalAirportId, DateTime departureDate);
        Task<Flight> UpdateFlightAsync(Flight flight);
    }
}