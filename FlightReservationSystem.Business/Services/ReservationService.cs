using FlightReservationSystem.Business.Interfaces;
using FlightReservationSystem.DataAccess.Interfaces;
using FlightReservationSystem.Entity.Enums;
using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Services;

public class ReservationService : IReservationService
{
    private readonly IGenericRepository<Reservation> _genericRepository;
    private readonly IGenericRepository<Flight> _flightRepository;
    private readonly IGenericRepository<Passenger> _passengerRepository;
    public ReservationService(IGenericRepository<Reservation> genericRepository, IGenericRepository<Flight> flightRepository, IGenericRepository<Passenger> passengerRepository)
    {
        _genericRepository = genericRepository;
        _flightRepository = flightRepository;
        _passengerRepository = passengerRepository;
    }
    public async Task<List<Reservation>> GetAllReservationsAsync()
    {
        return await _genericRepository.GetAllAsync();
    }
    public async Task<Reservation?> GetReservationByIdAsync(int id)
    {
        var existingReservation = await _genericRepository.GetByIdAsync(id);
        if (existingReservation == null)
        {
            throw new KeyNotFoundException($"Reservation with ID {id} not found.");
        }
        return existingReservation;
    }
    public async Task<Reservation> CreateReservationAsync(Reservation reservation)
    {
        var existingReservation = await _genericRepository.GetByIdAsync(reservation.Id);
        if (existingReservation != null)
        {
            throw new InvalidOperationException("Reservation with the same ID already exists.");
        }
        if (string.IsNullOrWhiteSpace(reservation.ReservationCode))
        {
            throw new ArgumentException("Reservation code cannot be empty.");
        }

        if (reservation.FlightId <= 0 || reservation.PassengerId <= 0)
        {
            throw new ArgumentException("Flight ID and Passenger ID must be positive.");
        }
        if (reservation.TotalPrice < 0)
        {
            throw new ArgumentException("Total price cannot be negative.");
        }
        if (await _flightRepository.AnyAsync(f => f.Id == reservation.FlightId))
        {
            throw new ArgumentException("Flight not found.");
        }
        if (await _passengerRepository.AnyAsync(p => p.Id == reservation.PassengerId))
        {
            throw new ArgumentException("Passenger not found.");
        }
        var existingReservationCode = await _genericRepository.AnyAsync(r => r.ReservationCode == reservation.ReservationCode);
        if (existingReservationCode)
        {
            throw new InvalidOperationException($"Reservation with code {reservation.ReservationCode} already exists.");
        }
        await _genericRepository.AddAsync(reservation);
        await _genericRepository.SaveChangesAsync();
        return reservation;
    }
    public async Task<Reservation> UpdateReservationAsync(Reservation reservation)
    {
        var existingReservation = await _genericRepository.GetByIdAsync(reservation.Id);
        if (existingReservation == null)
        {
            throw new KeyNotFoundException($"Reservation with ID {reservation.Id} not found.");
        }
        if (string.IsNullOrWhiteSpace(reservation.ReservationCode))
        {
            throw new ArgumentException("Reservation code cannot be empty.");
        }
        if (await _genericRepository.AnyAsync(r => r.ReservationCode == reservation.ReservationCode && r.Id != reservation.Id))
        {
            throw new InvalidOperationException($"Reservation with code {reservation.ReservationCode} already exists.");
        }
        if (await _flightRepository.AnyAsync(f => f.Id == reservation.FlightId))
        {
            throw new ArgumentException("Flight not found.");
        }
        if (await _passengerRepository.AnyAsync(p => p.Id == reservation.PassengerId))
        {
            throw new ArgumentException("Passenger not found.");
        }
        if (reservation.Status != ReservationStatus.Confirmed && reservation.Status != ReservationStatus.Cancelled && reservation.Status != ReservationStatus.Pending)
        {
            throw new ArgumentException("Invalid reservation status.");
        }
        if (reservation.FlightId <= 0 || reservation.PassengerId <= 0)
        {
            throw new ArgumentException("Flight ID and Passenger ID must be positive.");
        }
        if (reservation.TotalPrice < 0)
        {
            throw new ArgumentException("Total price cannot be negative.");
        }
        existingReservation.ReservationCode = reservation.ReservationCode; //automapper
        existingReservation.PassengerId = reservation.PassengerId;
        existingReservation.FlightId = reservation.FlightId;
        existingReservation.ReservationDate = reservation.ReservationDate;
        existingReservation.TotalPrice = reservation.TotalPrice;
        existingReservation.CancelReason = reservation.CancelReason;
        existingReservation.Status = reservation.Status;
        await _genericRepository.UpdateAsync(existingReservation);
        await _genericRepository.SaveChangesAsync();
        return existingReservation;
    }
    public async Task DeleteReservationAsync(int id)
    {
        var existingReservation = await _genericRepository.GetByIdAsync(id);
        if (existingReservation == null)
        {
            throw new KeyNotFoundException($"Reservation with ID {id} not found.");
        }
        await _genericRepository.DeleteAsync(existingReservation);
        await _genericRepository.SaveChangesAsync();
    }
    public async Task<List<Reservation>> GetReservationsByFlightIdAsync(int flightId)
    {
        var reservations = await _genericRepository.FindAsync(r => r.FlightId == flightId);
        if (reservations == null || reservations.Count == 0)
        {
            throw new KeyNotFoundException($"No reservations found for flight with ID {flightId}.");
        }
        return reservations;
    }
    public async Task<List<Reservation>> GetReservationsByPassengerIdAsync(int passengerId)
    {
        var reservations = await _genericRepository.FindAsync(r => r.PassengerId == passengerId);
        if (reservations == null || reservations.Count == 0)
        {
            throw new KeyNotFoundException($"No reservations found for passenger with ID {passengerId}.");
        }
        return reservations;
    }
    public async Task<List<Reservation>> GetReservationsByStatusAsync(ReservationStatus status)
    {
        var reservations = await _genericRepository.FindAsync(r => r.Status == status);
        if (reservations == null || reservations.Count == 0)
        {
            throw new KeyNotFoundException($"No reservations found with status {status}.");
        }
        return reservations;
    }
    public async Task<List<Reservation>> GetReservationsByDateIntervalAsync(DateTime startDate, DateTime endDate)
    {
        if (startDate > endDate)
        {
            throw new ArgumentException("Start date must be earlier than end date.");
        }
        if (startDate > DateTime.Now || endDate > DateTime.Now)
        {
            throw new ArgumentException("Start date and end date must be in the past.");
        }
        if (startDate == endDate)
        {
            throw new ArgumentException("Start date and end date cannot be the same.");
        }
        var reservations = await _genericRepository.FindAsync(r => r.ReservationDate >= startDate && r.ReservationDate <= endDate);
        if (reservations == null || reservations.Count == 0)
        {
            throw new KeyNotFoundException($"No reservations found between {startDate} and {endDate}.");
        }
        return reservations;
    }

    public async Task<Reservation> GetReservationByCodeAsync(string reservationCode)
    {
        var reservation = await _genericRepository.FirstOrDefaultAsync(r => r.ReservationCode == reservationCode);
        if (reservation == null)
        {
            throw new KeyNotFoundException($"Reservation with code {reservationCode} not found.");
        }
        return reservation;
    }
    public async Task<Reservation> CancelReservationAsync(int reservationId, string cancelReason)
    {
        var existingReservation = await _genericRepository.GetByIdAsync(reservationId);
        if (existingReservation == null)
        {
            throw new KeyNotFoundException($"Reservation with ID {reservationId} not found.");
        }
        if (existingReservation.Status == ReservationStatus.Cancelled)
        {
            throw new InvalidOperationException($"Reservation with ID {reservationId} is already cancelled.");
        }
        if (FlightStatus.Cancelled == (await _flightRepository.GetByIdAsync(existingReservation.FlightId)).Status)
        {
            throw new InvalidOperationException($"Cannot cancel reservation with ID {reservationId} because the flight is cancelled.");
        }
        if (FlightStatus.Completed == (await _flightRepository.GetByIdAsync(existingReservation.FlightId)).Status)
        {
            throw new InvalidOperationException($"Cannot cancel reservation with ID {reservationId} because the flight is completed.");
        }
        if (FlightStatus.Boarding == (await _flightRepository.GetByIdAsync(existingReservation.FlightId)).Status)
        {
            throw new InvalidOperationException($"Cannot cancel reservation with ID {reservationId} because the flight is boarding.");
        }
        if (FlightStatus.Departed == (await _flightRepository.GetByIdAsync(existingReservation.FlightId)).Status)
        {
            throw new InvalidOperationException($"Cannot cancel reservation with ID {reservationId} because the flight is departed.");
        }
        existingReservation.Status = ReservationStatus.Cancelled;
        existingReservation.CancelReason = cancelReason;
        await _genericRepository.UpdateAsync(existingReservation);
        await _genericRepository.SaveChangesAsync();
        return existingReservation;
    }
    public async Task<Reservation> ConfirmReservationAsync(int reservationId)
    {
        var existingReservation = await _genericRepository.GetByIdAsync(reservationId);
        if (existingReservation == null)
        {
            throw new KeyNotFoundException($"Reservation with ID {reservationId} not found.");
        }
        if (existingReservation.Status == ReservationStatus.Confirmed)
        {
            throw new InvalidOperationException($"Reservation with ID {reservationId} is already confirmed.");
        }
        if (FlightStatus.Cancelled == (await _flightRepository.GetByIdAsync(existingReservation.FlightId)).Status)
        {
            throw new InvalidOperationException($"Cannot confirm reservation with ID {reservationId} because the flight is cancelled.");
        }
        if (FlightStatus.Completed == (await _flightRepository.GetByIdAsync(existingReservation.FlightId)).Status)
        {
            throw new InvalidOperationException($"Cannot confirm reservation with ID {reservationId} because the flight is completed.");
        }
        existingReservation.Status = ReservationStatus.Confirmed;
        await _genericRepository.UpdateAsync(existingReservation);
        await _genericRepository.SaveChangesAsync();
        return existingReservation;
    }
    public async Task<Reservation> ExpireReservationAsync(int reservationId)
    {
        var existingReservation = await _genericRepository.GetByIdAsync(reservationId);
        if (existingReservation == null)
        {
            throw new KeyNotFoundException($"Reservation with ID {reservationId} not found.");
        }
        if (existingReservation.Status == ReservationStatus.Expired)
        {
            throw new InvalidOperationException($"Reservation with ID {reservationId} is already expired.");
        }
        if (FlightStatus.Cancelled == (await _flightRepository.GetByIdAsync(existingReservation.FlightId)).Status)
        {
            throw new InvalidOperationException($"Cannot expire reservation with ID {reservationId} because the flight is cancelled.");
        }
        if (FlightStatus.Completed == (await _flightRepository.GetByIdAsync(existingReservation.FlightId)).Status)
        {
            throw new InvalidOperationException($"Cannot expire reservation with ID {reservationId} because the flight is completed.");
        }
        if (FlightStatus.Boarding == (await _flightRepository.GetByIdAsync(existingReservation.FlightId)).Status)
        {
            throw new InvalidOperationException($"Cannot expire reservation with ID {reservationId} because the flight is boarding.");
        }
        existingReservation.Status = ReservationStatus.Expired;
        await _genericRepository.UpdateAsync(existingReservation);
        await _genericRepository.SaveChangesAsync();
        return existingReservation;
    }
}
