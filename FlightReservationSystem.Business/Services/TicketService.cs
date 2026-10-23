using FlightReservationSystem.Business.Interfaces;
using FlightReservationSystem.DataAccess.Interfaces;
using FlightReservationSystem.Entity;
using FlightReservationSystem.Entity.Enums;
using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Services;

public class TicketService : ITicketService
{
    private readonly IGenericRepository<Ticket> _genericRepository;
    private readonly IGenericRepository<Reservation> _reservationRepository;
    private readonly IGenericRepository<Passenger> _passengerRepository;
    private readonly IGenericRepository<Flight> _flightRepository;
    public TicketService(IGenericRepository<Ticket> genericRepository, IGenericRepository<Reservation> reservationRepository, IGenericRepository<Passenger> passengerRepository, IGenericRepository<Flight> flightRepository)
    {
        _genericRepository = genericRepository;
        _reservationRepository = reservationRepository;
        _passengerRepository = passengerRepository;
        _flightRepository = flightRepository;
    }

    public async Task<List<Ticket>> GetAllTicketsAsync()
    {
        return await _genericRepository.GetAllAsync();
    }

    public async Task<Ticket> GetTicketByIdAsync(int id)
    {
        var existingTicket = await _genericRepository.GetByIdAsync(id);
        if (existingTicket == null)
        {
            throw new KeyNotFoundException($"Ticket with ID {id} not found.");
        }
        return existingTicket;
    }

    public async Task<Ticket> BookTicketAsync(Ticket ticket)
    {
        var reservation = await _reservationRepository.GetByIdAsync(ticket.ReservationId);
        if (reservation == null)
        {
            throw new KeyNotFoundException($"Reservation with ID {ticket.ReservationId} not found.");
        }
        if (string.IsNullOrWhiteSpace(ticket.SeatNumber))
        {
            throw new ArgumentException("Seat number cannot be null or empty.");
        }
        if (ticket.BasePrice <= 0)
        {
            throw new ArgumentException("Ticket price must be a positive value.");
        }
        if (reservation.Status != ReservationStatus.Confirmed)
        {
            throw new InvalidOperationException($"Cannot book ticket for reservation with status {reservation.Status}.");
        }
        var passenger = await _passengerRepository.GetByIdAsync(reservation.PassengerId);
        if (passenger == null)
        {
            throw new KeyNotFoundException($"Passenger with ID {reservation.PassengerId} not found.");
        }
        var flight = await _flightRepository.GetByIdAsync(reservation.FlightId);
        if (flight == null)
        {
            throw new KeyNotFoundException($"Flight with ID {reservation.FlightId} not found.");
        }
        if (flight.DepartureTime <= DateTime.UtcNow)
        {
            throw new InvalidOperationException("Cannot book ticket for a flight that has already departed.");
        }
        if (await _genericRepository.AnyAsync(t => t.Reservation.FlightId == reservation.FlightId && t.SeatNumber == ticket.SeatNumber && t.Status != TicketStatus.Cancelled))
        {
            throw new InvalidOperationException($"Seat {ticket.SeatNumber} is already booked for this flight.");
        }
        ticket.Status = TicketStatus.Active;
        ticket.FinalPrice = ticket.BasePrice;
        ticket.CreatedDate = DateTime.UtcNow;
        await _genericRepository.AddAsync(ticket);
        await _genericRepository.SaveChangesAsync();
        return ticket;
    }
    public async Task<Ticket> CancelTicketAsync(int ticketId)
    {
        var existingTicket = await _genericRepository.GetByIdAsync(ticketId);
        if (existingTicket == null)
        {
            throw new KeyNotFoundException($"Ticket with ID {ticketId} not found.");
        }
        if (existingTicket.Status == TicketStatus.Cancelled)
        {
            throw new InvalidOperationException($"Ticket with ID {ticketId} is already cancelled.");
        }
        if (existingTicket.Status == TicketStatus.Used)
        {
            throw new InvalidOperationException($"Ticket with ID {ticketId} has already been used and cannot be cancelled.");
        }
        existingTicket.Status = TicketStatus.Cancelled;
        await _genericRepository.UpdateAsync(existingTicket);
        await _genericRepository.SaveChangesAsync();
        return existingTicket;
    }
    public async Task<List<Ticket>> GetTicketsByReservationId(int reservationId)
    {
        var reservation = await _reservationRepository.GetByIdAsync(reservationId);
        if (reservation == null)
        {
            throw new KeyNotFoundException($"Reservation with ID {reservationId} not found.");
        }
        if (reservation.Status != ReservationStatus.Confirmed)
        {
            throw new InvalidOperationException($"Cannot retrieve tickets for reservation with status {reservation.Status}.");
        }
        return await _genericRepository.FindAsync(t => t.ReservationId == reservationId);
    }
    public async Task<List<Ticket>> GetTicketsByFlightId(int flightId)
    {
        var flight = await _flightRepository.GetByIdAsync(flightId);
        if (flight == null)
        {
            throw new KeyNotFoundException($"Flight with ID {flightId} not found.");
        }
        if (flight.DepartureTime <= DateTime.UtcNow)
        {
            throw new InvalidOperationException("Cannot retrieve tickets for a flight that has already departed.");
        }
        var tickets = await _genericRepository.FindAsync(t => t.Reservation.FlightId == flightId);
        if (tickets == null || tickets.Count == 0)
        {
            throw new InvalidOperationException($"No tickets found for flight with ID {flightId}.");
        }
        return tickets;
    }
    public async Task<List<Ticket>> GetTicketsByStatus(TicketStatus status)
    {
        if (!Enum.IsDefined(typeof(TicketStatus), status))
        {
            throw new ArgumentException($"Invalid ticket status: {status}");
        }
        var tickets = await _genericRepository.FindAsync(t => t.Status == status);
        if (tickets.Count == 0)
        {
            throw new InvalidOperationException($"No tickets found with status {status}.");
        }
        return tickets;
    }

    public async Task<bool> ValidateSeatAvailabilityAsync(int reservationId, string seatNumber)
    {
        if (reservationId <= 0)
        {
            throw new ArgumentException("Reservation ID must be positive.");
        }

        if (string.IsNullOrWhiteSpace(seatNumber))
        {
            throw new ArgumentException("Seat number cannot be empty.");
        }

        var reservation = await _reservationRepository.GetByIdAsync(reservationId);

        if (reservation == null)
        {
            throw new KeyNotFoundException($"Reservation with ID {reservationId} not found.");
        }

        if (reservation.Status != ReservationStatus.Confirmed)
        {
            throw new InvalidOperationException($"Reservation status is {reservation.Status}.");
        }

        var flight = await _flightRepository.GetByIdAsync(reservation.FlightId);

        if (flight == null)
        {
            throw new KeyNotFoundException($"Flight with ID {reservation.FlightId} not found.");
        }

        bool isSeatTaken = await _genericRepository.AnyAsync(t =>
            t.Reservation.FlightId == reservation.FlightId &&
            t.SeatNumber == seatNumber &&
            t.Status != TicketStatus.Cancelled);

        return !isSeatTaken;
    }

}
