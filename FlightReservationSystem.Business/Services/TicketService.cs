using AutoMapper;
using FlightReservationSystem.Business.Dtos.TicketDtos;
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
    private readonly IGenericRepository<FlightPriceRule> _flightPriceRuleRepository;
    private readonly IMapper _mapper;
    public TicketService(IGenericRepository<Ticket> genericRepository, IGenericRepository<Reservation> reservationRepository, IGenericRepository<Passenger> passengerRepository, IGenericRepository<Flight> flightRepository, IGenericRepository<FlightPriceRule> flightPriceRuleRepository, IMapper mapper)
    {
        _genericRepository = genericRepository;
        _reservationRepository = reservationRepository;
        _passengerRepository = passengerRepository;
        _flightRepository = flightRepository;
        _flightPriceRuleRepository = flightPriceRuleRepository;
        _mapper = mapper;
    }

    private const string TicketIncludes = "Reservation.Flight";

    private async Task<Ticket> GetTicketWithDetailsAsync(int id)
    {
        return await _genericRepository.GetFirstOrDefaultAsync(t => t.Id == id, TicketIncludes);
    }

    public async Task<List<TicketResponseDto>> GetAllTicketsAsync()
    {
        var tickets = await _genericRepository.GetAllFilteredAsync(includeProperties: TicketIncludes);
        return _mapper.Map<List<TicketResponseDto>>(tickets);
    }

    public async Task<TicketResponseDto> GetTicketByIdAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Invalid ticket ID.");
        }
        var existingTicket = await GetTicketWithDetailsAsync(id);
        if (existingTicket == null)
        {
            throw new KeyNotFoundException($"Ticket with ID {id} not found.");
        }
        return _mapper.Map<TicketResponseDto>(existingTicket);
    }

    public async Task<TicketResponseDto> BookTicketAsync(BookTicketDto bookTicketDto)
    {
        if (bookTicketDto.ReservationId <= 0)
        {
            throw new ArgumentException("Invalid reservation ID.");
        }
        if (string.IsNullOrWhiteSpace(bookTicketDto.SeatNumber))
        {
            throw new ArgumentException("Seat number cannot be null or empty.");
        }
        var reservation = await _reservationRepository.GetByIdAsync(bookTicketDto.ReservationId);
        if (reservation == null)
        {
            throw new KeyNotFoundException($"Reservation with ID {bookTicketDto.ReservationId} not found.");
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
        if (flight.Status != FlightStatus.Scheduled)
        {
            throw new InvalidOperationException("Tickets can only be booked for scheduled flights.");
        }
        if (flight.DepartureTime <= DateTime.Now)
        {
            throw new InvalidOperationException(
                "Cannot book ticket for a flight that has already departed.");
        }
        var booked = await _genericRepository.AnyAsync(t => t.Reservation.FlightId == reservation.FlightId && t.SeatNumber == bookTicketDto.SeatNumber &&
            t.Status != TicketStatus.Cancelled &&
            t.Reservation.Status != ReservationStatus.Cancelled &&
            t.Reservation.Status != ReservationStatus.Expired);
        if (booked)
        {
            throw new InvalidOperationException($"Seat {bookTicketDto.SeatNumber} is already booked for this flight.");
        }
        bool seatMatchesClass = await IsSeatInClassAsync(reservation.FlightId,bookTicketDto.SeatNumber,bookTicketDto.ClassType);
        if (!seatMatchesClass)
        {
            throw new InvalidOperationException(
                "The selected seat does not belong to the chosen ticket class.");
        }
        var ticketPriceRule = (await _flightPriceRuleRepository.FindAsync(r => r.FlightId == reservation.FlightId && r.ClassType == bookTicketDto.ClassType)).FirstOrDefault();
        if (ticketPriceRule == null)
        {
            throw new InvalidOperationException($"No price rule found for flight ID {reservation.FlightId} and class type {bookTicketDto.ClassType}.");
        }
        if (ticketPriceRule.AvailableSeatLimit <= 0)
        {
            throw new InvalidOperationException($"No available seats for flight ID {reservation.FlightId} and class type {bookTicketDto.ClassType}.");
        }
        var ticket = _mapper.Map<Ticket>(bookTicketDto);
        ticket.BasePrice = ticketPriceRule.BasePrice;
        ticket.Status = TicketStatus.Active;
        ticket.FinalPrice = ticket.BasePrice * (1 - ticketPriceRule.DiscountPercentage / 100);
        ticket.CreatedDate = DateTime.Now;
        await _genericRepository.AddAsync(ticket);
        await _genericRepository.SaveChangesAsync();
        return _mapper.Map<TicketResponseDto>(await GetTicketWithDetailsAsync(ticket.Id));
    }
    public async Task<TicketResponseDto> CancelTicketAsync(int ticketId, CancelTicketDto cancelTicketDto)
    {
        if (ticketId <= 0)
        {
            throw new ArgumentException("Invalid ticket ID.");
        }
        var existingTicket = await GetTicketWithDetailsAsync(ticketId);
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
        return _mapper.Map<TicketResponseDto>(existingTicket);
    }
    public async Task<List<TicketResponseDto>> GetTicketsByReservationId(int reservationId)
    {
        if (reservationId <= 0)
        {
            throw new ArgumentException("Reservation ID must be positive.");
        }
        var reservation = await _reservationRepository.GetByIdAsync(reservationId);
        if (reservation == null)
        {
            throw new KeyNotFoundException($"Reservation with ID {reservationId} not found.");
        }
        if (reservation.Status != ReservationStatus.Confirmed)
        {
            throw new InvalidOperationException($"Cannot retrieve tickets for reservation with status {reservation.Status}.");
        }
        return _mapper.Map<List<TicketResponseDto>>(await _genericRepository.GetAllFilteredAsync(t => t.ReservationId == reservationId, includeProperties: TicketIncludes));
    }
    public async Task<List<TicketResponseDto>> GetTicketsByFlightId(int flightId)
    {
        if (flightId <= 0)
        {
            throw new ArgumentException("Flight ID must be positive.");
        }
        var flight = await _flightRepository.GetByIdAsync(flightId);
        if (flight == null)
        {
            throw new KeyNotFoundException($"Flight with ID {flightId} not found.");
        }
        if (flight.DepartureTime <= DateTime.Now)
        {
            throw new InvalidOperationException("Cannot retrieve tickets for a flight that has already departed.");
        }
        var tickets = await _genericRepository.GetAllFilteredAsync(t => t.Reservation.FlightId == flightId, includeProperties: TicketIncludes);
        if (tickets == null || tickets.Count == 0)
        {
            throw new InvalidOperationException($"No tickets found for flight with ID {flightId}.");
        }
        return _mapper.Map<List<TicketResponseDto>>(tickets);
    }
    public async Task<List<TicketResponseDto>> GetTicketsByStatus(TicketStatus status)
    {
        if (!Enum.IsDefined(typeof(TicketStatus), status))
        {
            throw new ArgumentException($"Invalid ticket status: {status}");
        }
        var tickets = await _genericRepository.GetAllFilteredAsync(t => t.Status == status, includeProperties: TicketIncludes);
        if (tickets.Count == 0)
        {
            throw new InvalidOperationException($"No tickets found with status {status}.");
        }
        
        return _mapper.Map<List<TicketResponseDto>>(tickets);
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
        if (flight.Status != FlightStatus.Scheduled)
        {
            throw new InvalidOperationException("Seats can only be checked for scheduled flights.");
        }
        bool isSeatTaken = await _genericRepository.AnyAsync(t =>
            t.Reservation.FlightId == reservation.FlightId &&
            t.SeatNumber == seatNumber &&
            t.Status != TicketStatus.Cancelled);

        return !isSeatTaken;
    }
    private async Task<bool> IsSeatInClassAsync(int flightId, string seatNumber, ClassType classType)
    {
        var flight = await _flightRepository.GetFirstOrDefaultAsync(f => f.Id == flightId, "Aircraft");
        if (flight == null)
        {
            throw new KeyNotFoundException("Flight not found.");
        }
        var aircraft = flight.Aircraft;
        if (aircraft == null)
        {
            throw new InvalidOperationException("Aircraft information is not available.");
        }
        var parts = seatNumber.ToUpper().Trim();
        if (parts.Length < 2)
        {
            return false;
        }
        var rowText = parts.Substring(0, parts.Length - 1);
        var seatLetter = parts[parts.Length - 1];
        if (!int.TryParse(rowText, out int rowNumber) || rowNumber <= 0)
        {
            return false;
        }
        if (seatLetter != 'A' && seatLetter != 'B' && seatLetter != 'C')
        {
            return false;
        }
        int businessRows = (int)Math.Ceiling(aircraft.BusinessClassSeats / 3.0);
        int economyRows = (int)Math.Ceiling(aircraft.EconomyClassSeats / 3.0);
        if (rowNumber > businessRows + economyRows)
        {
            return false;
        }
        if (classType == ClassType.Business)
        {
            return rowNumber <= businessRows;
        }
        if (classType == ClassType.Economy)
        {
            return rowNumber > businessRows;
        }
        return false;
    }
}
