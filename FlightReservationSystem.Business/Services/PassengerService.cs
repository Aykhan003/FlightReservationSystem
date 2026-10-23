using FlightReservationSystem.Business.Interfaces;
using FlightReservationSystem.DataAccess.Interfaces;
using FlightReservationSystem.Entity;
using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Services;

public class PassengerService : IPassengerService
{
    private readonly IGenericRepository<Passenger> _genericRepository;
    private readonly IGenericRepository<Reservation> _reservationRepository;
    private readonly IGenericRepository<Ticket> _ticketRepository;
    public PassengerService(IGenericRepository<Passenger> genericRepository, IGenericRepository<Reservation> reservationRepository, IGenericRepository<Ticket> ticketRepository)
    {
        _genericRepository = genericRepository;
        _reservationRepository = reservationRepository;
        _ticketRepository = ticketRepository;
    }

    public async Task<List<Passenger>> GetAllPassengersAsync()
    {
        return await _genericRepository.GetAllAsync();
    }

    public async Task<Passenger?> GetPassengerByIdAsync(int id)
    {
        var existingPassenger = await _genericRepository.GetByIdAsync(id);
        if (existingPassenger == null)
        {
            throw new KeyNotFoundException($"Passenger with ID {id} not found.");
        }
        return existingPassenger;
    }

    public async Task<Passenger> CreatePassengerAsync(Passenger passenger)
    {
        var existingPassenger = await _genericRepository.GetByIdAsync(passenger.Id);
        if (existingPassenger != null)
        {
            throw new InvalidOperationException("Passenger with the same ID already exists.");
        }
        if (string.IsNullOrWhiteSpace(passenger.FullName) || string.IsNullOrWhiteSpace(passenger.PassportNumber) || string.IsNullOrWhiteSpace(passenger.Email))
        {
            throw new ArgumentException("Passenger full name, passport number, and email cannot be empty.");
        }
        if (!passenger.Email.Contains("@"))
        {
            throw new ArgumentException("Passenger email must be a valid email address.");
        }
        if (passenger.DateOfBirth >= DateTime.Now)
        {
            throw new ArgumentException("Passenger date of birth must be in the past.");
        }
        if (await _genericRepository.AnyAsync(p => p.PassportNumber == passenger.PassportNumber))
        {
            throw new InvalidOperationException($"Passenger with passport number {passenger.PassportNumber} already exists.");
        }
        if (await _genericRepository.AnyAsync(p => p.Email == passenger.Email))
        {
            throw new InvalidOperationException($"Passenger with email {passenger.Email} already exists.");
        }
        await _genericRepository.AddAsync(passenger);
        await _genericRepository.SaveChangesAsync();
        return passenger;
    }
    public async Task<Passenger> UpdatePassengerAsync(Passenger passenger)
    {
        var existingPassenger = await _genericRepository.GetByIdAsync(passenger.Id);
        if (existingPassenger == null)
        {
            throw new KeyNotFoundException($"Passenger with ID {passenger.Id} not found.");
        }
        if (string.IsNullOrWhiteSpace(passenger.FullName) || string.IsNullOrWhiteSpace(passenger.PassportNumber) || string.IsNullOrWhiteSpace(passenger.Email))
        {
            throw new ArgumentException("Passenger full name, passport number, and email cannot be empty.");
        }
        if (!passenger.Email.Contains("@"))
        {
            throw new ArgumentException("Passenger email must be a valid email address.");
        }
        if (passenger.DateOfBirth >= DateTime.Now)
        {
            throw new ArgumentException("Passenger date of birth must be in the past.");
        }
        var passengerWithSamePassport = (await _genericRepository.FindAsync(p => p.PassportNumber == passenger.PassportNumber && p.Id != passenger.Id)).FirstOrDefault();
        if (passengerWithSamePassport != null)
        {
            throw new InvalidOperationException($"Passenger with passport number {passenger.PassportNumber} already exists.");
        }
        if (passenger.Email != existingPassenger.Email)
        {
            var passengerWithSameEmail = (await _genericRepository.FindAsync(p => p.Email == passenger.Email && p.Id != passenger.Id)).FirstOrDefault();
            if (passengerWithSameEmail != null)
            {
                throw new InvalidOperationException($"Passenger with email {passenger.Email} already exists.");
            }
        }
        if (passenger.DateOfBirth != existingPassenger.DateOfBirth)
        {
            throw new InvalidOperationException("Passenger date of birth cannot be changed.");
        }
        await _genericRepository.UpdateAsync(passenger);
        await _genericRepository.SaveChangesAsync();
        return passenger;
    }
    public async Task DeletePassengerAsync(int id)
    {
        var existingPassenger = await _genericRepository.GetByIdAsync(id);
        if (existingPassenger == null)
        {
            throw new KeyNotFoundException($"Passenger with ID {id} not found.");
        }
        await _genericRepository.DeleteAsync(existingPassenger);
        await _genericRepository.SaveChangesAsync();
    }

    public async Task<Passenger> GetPassengerByPassportNumberAsync(string passportNumber)
    {
        var passenger = await _genericRepository.FirstOrDefaultAsync(p => p.PassportNumber == passportNumber);
        if (passenger == null)
        {
            throw new KeyNotFoundException($"Passenger with passport number {passportNumber} not found.");
        }
        return passenger;
    }

    public async Task<List<Reservation>> GetPassengerReservationsAsync(int passengerId)
    {
        var passenger = await _genericRepository.GetByIdAsync(passengerId);
        if (passenger == null)
        {
            throw new KeyNotFoundException($"Passenger with ID {passengerId} not found.");
        }
        var reservations = await _reservationRepository.FindAsync(r => r.PassengerId == passengerId);
        if (reservations == null || reservations.Count == 0)
        {
            throw new KeyNotFoundException($"No reservations found for passenger with ID {passengerId}.");
        }
        return reservations;
    }

    public async Task<List<Ticket>> GetPassengerTicketsAsync(int passengerId)
    {
        var passenger = await _genericRepository.GetByIdAsync(passengerId);
        if (passenger == null)
        {
            throw new KeyNotFoundException($"Passenger with ID {passengerId} not found.");
        }
        var reservations = await _reservationRepository.FindAsync(r => r.PassengerId == passengerId);
        var reservationIds = reservations.Select(r => r.Id).ToList();
        var tickets = await _ticketRepository.FindAsync(t => reservationIds.Contains(t.ReservationId));
        if (tickets.Count == 0)
        {
            throw new KeyNotFoundException($"No tickets found for passenger with ID {passengerId}.");
        }
        return tickets;
    }

    public async Task<List<Passenger>> SearchPassengersAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            throw new ArgumentException("Search term cannot be empty.");
        }
        var passengers = await _genericRepository.GetAllFilteredAsync(p =>
            p.FullName.Contains(searchTerm) ||
            p.PassportNumber.Contains(searchTerm) ||
            p.Email.Contains(searchTerm));
        if (passengers.Count == 0)
        {
            throw new KeyNotFoundException($"No passengers found matching the search term '{searchTerm}'.");
        }
        return passengers;
    }

}
