using FlightReservationSystem.DataAccess.Interfaces;
using FlightReservationSystem.Entity;
using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Services;

public class TicketService
{
    private readonly IGenericRepository<Ticket> _genericRepository;
    private readonly IGenericRepository<Reservation> _reservationRepository;
    private readonly IGenericRepository<Passenger> _passengerRepository;
    private readonly IGenericRepository<Flight> _flightRepository;
    public TicketService(IGenericRepository<Ticket> genericRepository, IGenericRepository<Reservation> reservationRepository, IGenericRepository<Passenger> passengerRepository)
    {
        _genericRepository = genericRepository;
        _reservationRepository = reservationRepository;
        _passengerRepository = passengerRepository;
    }

    public async Task<List<Ticket>> GetAllTicketsAsync()
    {
        return await _genericRepository.GetAllAsync();
    }

    public async Task<Ticket?> GetTicketByIdAsync(int id)
    {
        var existingTicket = await _genericRepository.GetByIdAsync(id);
        if (existingTicket == null)
        {
            throw new KeyNotFoundException($"Ticket with ID {id} not found.");
        }
        return existingTicket;
    }

    public async Task<Ticket> CreateTicketAsync(Ticket ticket)
    {
        var existingTicket = await _genericRepository.GetByIdAsync(ticket.Id);
        if (existingTicket != null)
        {
            throw new InvalidOperationException("Ticket with the same ID already exists.");
        }
        if (ticket.BasePrice <= 0)
        {
            throw new ArgumentException("Ticket price must be positive.");
        }
        if (ticket.ReservationId <= 0)
        {
            throw new ArgumentException("Reservation ID must be positive.");
        }
        if (string.IsNullOrWhiteSpace(ticket.SeatNumber))
        {
            throw new ArgumentException("Seat number cannot be empty.");
        }
        var reservation = await _reservationRepository.GetByIdAsync(ticket.ReservationId);
        if (reservation == null)
        {
            throw new KeyNotFoundException($"Reservation with ID {ticket.ReservationId} not found.");
        }
        if (await _genericRepository.AnyAsync(t => t.ReservationId == ticket.ReservationId && t.SeatNumber == ticket.SeatNumber))
        {
            throw new InvalidOperationException($"Seat {ticket.SeatNumber} is already booked for reservation ID {ticket.ReservationId}.");
        }
        var passenger = await _passengerRepository.GetByIdAsync(reservation.PassengerId);
        if (passenger == null)
        {
            throw new KeyNotFoundException($"Passenger with ID {reservation.PassengerId} not found.");
        }
        var flight = await _flightRepository.AnyAsync(f => f.Id == reservation.FlightId);
        if (flight == null)
        {
            throw new KeyNotFoundException($"Flight with ID {reservation.FlightId} not found.");
        }
        await _genericRepository.AddAsync(ticket);
        await _genericRepository.SaveChangesAsync();
        return ticket;
    }
}
