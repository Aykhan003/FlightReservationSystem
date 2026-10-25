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
        if (bookTicketDto == null)
        {
            throw new ArgumentNullException(nameof(bookTicketDto));
        }
        if (bookTicketDto.ReservationId <= 0)
        {
            throw new ArgumentException("Invalid reservation ID.");
        }
        if (string.IsNullOrWhiteSpace(bookTicketDto.SeatNumber))
        {
            throw new ArgumentException("Seat number cannot be null or empty.");
        }
        var seatNumber = bookTicketDto.SeatNumber.Trim().ToUpper();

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
        var flight = await _flightRepository.GetFirstOrDefaultAsync(f => f.Id == reservation.FlightId, "Aircraft");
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

        var activeTickets = await _genericRepository.FindAsync(t => t.FlightId == flight.Id && t.Status != TicketStatus.Cancelled);
        if (activeTickets.Any(t => t.SeatNumber == seatNumber))
        {
            throw new InvalidOperationException($"Seat {seatNumber} is already booked for this flight.");
        }
        if (!IsSeatInClass(flight.Aircraft, seatNumber, bookTicketDto.ClassType))
        {
            throw new InvalidOperationException(
                "The selected seat does not belong to the chosen ticket class.");
        }
        var ticketPriceRule = (await _flightPriceRuleRepository.FindAsync(r => r.FlightId == flight.Id && r.ClassType == bookTicketDto.ClassType)).FirstOrDefault();
        if (ticketPriceRule == null)
        {
            throw new InvalidOperationException($"No price rule found for flight ID {flight.Id} and class type {bookTicketDto.ClassType}.");
        }
        int capacity = GetClassCapacity(flight.Aircraft, bookTicketDto.ClassType, ticketPriceRule);
        if (activeTickets.Count(t => t.ClassType == bookTicketDto.ClassType) >= capacity)
        {
            throw new InvalidOperationException($"No available seats for flight ID {flight.Id} and class type {bookTicketDto.ClassType}.");
        }

        var ticket = _mapper.Map<Ticket>(bookTicketDto);
        ticket.FlightId = flight.Id;
        ticket.SeatNumber = seatNumber;
        // Price is always calculated by the system from the flight's price rule.
        ticket.BasePrice = ticketPriceRule.BasePrice;
        ticket.FinalPrice = ticket.BasePrice * (1 - ticketPriceRule.DiscountPercentage / 100m);
        ticket.Status = TicketStatus.Active;
        ticket.CreatedDate = DateTime.Now;

        reservation.TotalPrice += ticket.FinalPrice;
        reservation.UpdatedDate = DateTime.Now;

        await _genericRepository.BeginTransactionAsync();
        try
        {
            await _genericRepository.AddAsync(ticket);
            await _genericRepository.SaveChangesAsync();
            await _genericRepository.CommitTransactionAsync();
        }
        catch
        {
            await _genericRepository.RollbackTransactionAsync();
            throw;
        }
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

        // The seat becomes available again because the unique seat index ignores cancelled tickets.
        existingTicket.Status = TicketStatus.Cancelled;
        existingTicket.UpdatedDate = DateTime.Now;

        var reservation = existingTicket.Reservation;
        reservation.TotalPrice = Math.Max(0, reservation.TotalPrice - existingTicket.FinalPrice);
        reservation.UpdatedDate = DateTime.Now;

        await _genericRepository.BeginTransactionAsync();
        try
        {
            await _genericRepository.SaveChangesAsync();
            await _genericRepository.CommitTransactionAsync();
        }
        catch
        {
            await _genericRepository.RollbackTransactionAsync();
            throw;
        }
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
        var tickets = await _genericRepository.GetAllFilteredAsync(t => t.FlightId == flightId, includeProperties: TicketIncludes);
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
        var normalizedSeat = seatNumber.Trim().ToUpper();
        bool isSeatTaken = await _genericRepository.AnyAsync(t =>
            t.FlightId == reservation.FlightId &&
            t.SeatNumber == normalizedSeat &&
            t.Status != TicketStatus.Cancelled);

        return !isSeatTaken;
    }

    // How many seats of a class can be sold on a flight: the aircraft's seats for that class,
    // further limited by the price rule's AvailableSeatLimit.
    private static int GetClassCapacity(Aircraft aircraft, ClassType classType, FlightPriceRule? rule)
    {
        int aircraftSeats = classType == ClassType.Business
            ? aircraft.BusinessClassSeats
            : aircraft.EconomyClassSeats;

        return rule == null ? aircraftSeats : Math.Min(aircraftSeats, rule.AvailableSeatLimit);
    }

    // Seat layout: 3 seats per row (A, B, C). Business rows come first, economy rows after them.
    private static bool IsSeatInClass(Aircraft aircraft, string seatNumber, ClassType classType)
    {
        if (aircraft == null)
        {
            throw new InvalidOperationException("Aircraft information is not available.");
        }
        if (seatNumber.Length < 2)
        {
            return false;
        }
        var rowText = seatNumber.Substring(0, seatNumber.Length - 1);
        var seatLetter = seatNumber[seatNumber.Length - 1];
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
        return rowNumber > businessRows;
    }
}
