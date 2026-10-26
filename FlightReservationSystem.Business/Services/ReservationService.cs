using FlightReservationSystem.Business.Exceptions;
using FlightReservationSystem.Business.Exceptions.FlightExceptions;
using FlightReservationSystem.Business.Exceptions.PassengerExceptions;
using FlightReservationSystem.Business.Exceptions.ReservationExceptions;

namespace FlightReservationSystem.Business.Services;

public class ReservationService : IReservationService
{
    private readonly IGenericRepository<Reservation> _genericRepository;
    private readonly IGenericRepository<Flight> _flightRepository;
    private readonly IGenericRepository<Passenger> _passengerRepository;
    private readonly IGenericRepository<Ticket> _ticketRepository;
    private readonly IGenericRepository<FlightPriceRule> _flightPriceRuleRepository;
    private readonly IMapper _mapper;
    public ReservationService(IGenericRepository<Reservation> genericRepository, IGenericRepository<Flight> flightRepository, IGenericRepository<Passenger> passengerRepository,IGenericRepository<Ticket> ticketRepository,IGenericRepository<FlightPriceRule> flightPriceRuleRepository,IMapper mapper)
    {
        _genericRepository = genericRepository;
        _flightRepository = flightRepository;
        _passengerRepository = passengerRepository;
        _ticketRepository = ticketRepository;
        _flightPriceRuleRepository = flightPriceRuleRepository;
        _mapper = mapper;
    }
    private const string ReservationIncludes = "Passenger,Flight,Tickets";

    private async Task<Reservation?> GetReservationWithDetailsAsync(int id)
    {
        return await _genericRepository.GetFirstOrDefaultAsync(r => r.Id == id, ReservationIncludes);
    }

    private static string GenerateReservationCode()
    {
        return "RSV" + Guid.NewGuid().ToString("N").Substring(0, 10).ToUpperInvariant();
    }

    public async Task<List<ReservationResponseDto>> GetAllReservationsAsync()
    {
        var reservations = await _genericRepository.GetAllFilteredAsync(includeProperties: ReservationIncludes);
        return _mapper.Map<List<ReservationResponseDto>>(reservations);
    }
    public async Task<ReservationResponseDto?> GetReservationByIdAsync(int id)
    {
        if (id <= 0)
        {
            throw new InvalidReservationIdException("Invalid reservation ID.");
        }
        var existingReservation = await GetReservationWithDetailsAsync(id);
        if (existingReservation == null)
        {
            throw new NotFoundException($"Reservation with ID {id} not found.");
        }
        return _mapper.Map<ReservationResponseDto>(existingReservation);
    }
    public async Task<ReservationResponseDto> CreateReservationAsync(CreateReservationDto createReservationDto)
    {
        if (createReservationDto == null)
        {
            throw new ArgumentNullException(nameof(createReservationDto));
        }
        if (createReservationDto.PassengerId <= 0 || createReservationDto.FlightId <= 0)
        {
            throw new InvalidIdException("Invalid passenger or flight ID.");
        }
        var passenger = await _passengerRepository.GetByIdAsync(createReservationDto.PassengerId);
        var flight = await _flightRepository.GetFirstOrDefaultAsync(f => f.Id == createReservationDto.FlightId, "Aircraft");
        if (passenger == null)
        {
            throw new NotFoundException("Passenger not found.");
        }
        if (flight == null)
        {
            throw new NotFoundException("Flight not found.");
        }
        if (flight.Status != FlightStatus.Scheduled)
        {
            throw new CannotCreateReservationException("Reservations can only be created for scheduled flights.");
        }
        if (flight.DepartureTime <= DateTime.Now)
        {
            throw new CannotCreateReservationException("Cannot create a reservation for a flight that has already departed.");
        }
        if (createReservationDto.Tickets == null || createReservationDto.Tickets.Count == 0)
            throw new ArgumentException("At least one ticket is required.");

        var rules = await _flightPriceRuleRepository.FindAsync(r => r.FlightId == flight.Id);
        var activeTickets = await _ticketRepository.FindAsync(t => t.FlightId == flight.Id && t.Status != TicketStatus.Cancelled);

        var reservation = _mapper.Map<Reservation>(createReservationDto);
        reservation.ReservationCode = GenerateReservationCode();
        reservation.ReservationDate = DateTime.Now;
        reservation.CreatedDate = DateTime.Now;
        reservation.Status = ReservationStatus.Pending;
        reservation.Passenger = passenger;
        reservation.Flight = flight;

        foreach (var item in createReservationDto.Tickets)
        {
            if (string.IsNullOrWhiteSpace(item.SeatNumber))
            {
                throw new CannotBeEmptyException("Seat number cannot be empty.");
            }
            var seatNumber = item.SeatNumber.Trim().ToUpper();

            var rule = rules.FirstOrDefault(r => r.ClassType == item.ClassType);
            if (rule == null)
            {
                throw new InvalidOperationException($"No price rule found for {item.ClassType} class on this flight.");
            }
            if (!IsSeatInClass(flight.Aircraft, seatNumber, item.ClassType))
            {
                throw new InvalidOperationException($"Seat {seatNumber} does not belong to {item.ClassType} class.");
            }
            if (reservation.Tickets.Any(t => t.SeatNumber == seatNumber))
            {
                throw new InvalidOperationException($"Seat {seatNumber} was entered more than once.");
            }
            if (activeTickets.Any(t => t.SeatNumber == seatNumber))
            {
                throw new InvalidOperationException($"Seat {seatNumber} is already booked.");
            }

            int capacity = GetClassCapacity(flight.Aircraft, item.ClassType, rule);
            int alreadySold = activeTickets.Count(t => t.ClassType == item.ClassType);
            int inThisReservation = reservation.Tickets.Count(t => t.ClassType == item.ClassType);
            if (alreadySold + inThisReservation + 1 > capacity)
            {
                throw new InvalidOperationException($"No more {item.ClassType} seats are available on this flight.");
            }

            reservation.Tickets.Add(new Ticket
            {
                FlightId = flight.Id,
                SeatNumber = seatNumber,
                ClassType = item.ClassType,
                // Price is always calculated by the system from the flight's price rule.
                BasePrice = rule.BasePrice,
                FinalPrice = rule.BasePrice * (1 - rule.DiscountPercentage / 100m),
                Status = TicketStatus.Active,
                CreatedDate = DateTime.Now
            });
        }
        reservation.TotalPrice = reservation.Tickets.Sum(t => t.FinalPrice);

        await _genericRepository.BeginTransactionAsync();
        try
        {
            await _genericRepository.AddAsync(reservation);
            await _genericRepository.SaveChangesAsync();
            await _genericRepository.CommitTransactionAsync();
        }
        catch
        {
            await _genericRepository.RollbackTransactionAsync();
            throw;
        }
        return _mapper.Map<ReservationResponseDto>(reservation);
    }
    public async Task<ReservationResponseDto> UpdateReservationAsync(int id, CreateReservationDto updateReservationDto)
    {
        if (updateReservationDto == null)
        {
            throw new ArgumentNullException(nameof(updateReservationDto), "Reservation data cannot be null.");
        }
        if (id <= 0)
        {
            throw new ArgumentException("Invalid reservation ID.");
        }
        var existingReservation = await _genericRepository.GetByIdAsync(id);
        if (existingReservation == null)
        {
            throw new KeyNotFoundException($"Reservation with ID {id} not found.");
        }
        var flight = await _flightRepository.GetByIdAsync(updateReservationDto.FlightId);
        var passenger = await _passengerRepository.GetByIdAsync(updateReservationDto.PassengerId);
        if (updateReservationDto.FlightId <= 0 || updateReservationDto.PassengerId <= 0)
        {
            throw new ArgumentException("Flight ID and Passenger ID must be positive.");
        }
        if (flight == null)
        {
            throw new KeyNotFoundException("Flight not found.");
        }
        if (passenger == null)
        {
            throw new KeyNotFoundException("Passenger not found.");
        }
        if (flight.Status != FlightStatus.Scheduled)
        {
            throw new InvalidOperationException(
                "Reservations can only be updated for scheduled flights.");
        }
        if (updateReservationDto.FlightId <= 0 || updateReservationDto.PassengerId <= 0)
        {
            throw new ArgumentException("Flight ID and Passenger ID must be positive.");
        }
        // Tickets are tied to the flight (seat + price), so a reservation that already has
        // active tickets cannot be moved to another flight; cancel it and create a new one instead.
        if (existingReservation.FlightId != updateReservationDto.FlightId &&
            await _ticketRepository.AnyAsync(t => t.ReservationId == id && t.Status != TicketStatus.Cancelled))
        {
            throw new InvalidOperationException("A reservation with active tickets cannot be moved to another flight. Cancel it and create a new reservation.");
        }
        _mapper.Map(updateReservationDto, existingReservation);
        existingReservation.UpdatedDate = DateTime.Now;
        await _genericRepository.UpdateAsync(existingReservation);
        await _genericRepository.SaveChangesAsync();
        return _mapper.Map<ReservationResponseDto>(await GetReservationWithDetailsAsync(id));
    }
    public async Task DeleteReservationAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Invalid reservation ID.");
        }
        var existingReservation = await _genericRepository.GetByIdAsync(id);
        if (existingReservation == null)
        {
            throw new KeyNotFoundException($"Reservation with ID {id} not found.");
        }
        await _genericRepository.DeleteAsync(existingReservation);
        await _genericRepository.SaveChangesAsync();
    }
    public async Task<List<ReservationSummaryDto>> GetReservationsByFlightIdAsync(int flightId)
    {
        if (flightId <= 0)
        {
            throw new InvalidFlightIdException("Invalid flight ID.");
        }
        var reservations = await _genericRepository.GetAllFilteredAsync(r => r.FlightId == flightId, includeProperties: ReservationIncludes);
        if (reservations == null || reservations.Count == 0)
        {
            throw new NotFoundException($"No reservations found for flight with ID {flightId}.");
        }
        return _mapper.Map<List<ReservationSummaryDto>>(reservations);
    }
    public async Task<List<ReservationSummaryDto>> GetReservationsByPassengerIdAsync(int passengerId)
    {
        if (passengerId <= 0)
        {
            throw new InvalidPassengerIdException("Invalid passenger ID.");
        }
        var reservations = await _genericRepository.GetAllFilteredAsync(r => r.PassengerId == passengerId, includeProperties: ReservationIncludes);
        if (reservations == null || reservations.Count == 0)
        {
            throw new NotFoundException($"No reservations found for passenger with ID {passengerId}.");
        }
        return _mapper.Map<List<ReservationSummaryDto>>(reservations);
    }
    public async Task<List<ReservationSummaryDto>> GetReservationsByStatusAsync(ReservationStatus status)
    {
        if (!Enum.IsDefined(typeof(ReservationStatus), status))
        {
            throw new InvalidReservationStatusException("Invalid reservation status.");
        }
        var reservations = await _genericRepository.GetAllFilteredAsync(r => r.Status == status, includeProperties: ReservationIncludes);
        if (reservations == null || reservations.Count == 0)
        {
            throw new NotFoundException($"No reservations found with status {status}.");
        }
        return _mapper.Map<List<ReservationSummaryDto>>(reservations);
    }
    public async Task<List<ReservationSummaryDto>> GetReservationsByDateIntervalAsync(DateTime startDate, DateTime endDate)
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
        var reservations = await _genericRepository.GetAllFilteredAsync(r => r.ReservationDate >= startDate && r.ReservationDate <= endDate, includeProperties: ReservationIncludes);
        if (reservations == null || reservations.Count == 0)
        {
            throw new KeyNotFoundException($"No reservations found between {startDate} and {endDate}.");
        }
        return _mapper.Map<List<ReservationSummaryDto>>(reservations);
    }

    public async Task<ReservationResponseDto> GetReservationByCodeAsync(string reservationCode)
    {
        if (string.IsNullOrWhiteSpace(reservationCode))
        {
            throw new CannotBeEmptyException("Reservation code cannot be empty.");
        }
        var reservation = await _genericRepository.GetFirstOrDefaultAsync(r => r.ReservationCode == reservationCode, ReservationIncludes);
        if (reservation == null)
        {
            throw new NotFoundException($"Reservation with code {reservationCode} not found.");
        }
        return _mapper.Map<ReservationResponseDto>(reservation);
    }
    public async Task<ReservationResponseDto> CancelReservationAsync(int reservationId, CancelReservationDto cancelReservationDto)
    {
        if (cancelReservationDto == null || string.IsNullOrWhiteSpace(cancelReservationDto.Reason))
        {
            throw new CannotBeEmptyException("Cancel reason cannot be empty.");
        }
        var existingReservation = await GetReservationWithDetailsAsync(reservationId);
        if (existingReservation == null)
        {
            throw new NotFoundException($"Reservation with ID {reservationId} not found.");
        }
        if (existingReservation.Status == ReservationStatus.Cancelled)
        {
            throw new InvalidReservationStatusException($"Reservation with ID {reservationId} is already cancelled.");
        }
        if (FlightStatus.Cancelled == (await _flightRepository.GetByIdAsync(existingReservation.FlightId)).Status)
        {
            throw new CannotBeCancelException($"Cannot cancel reservation with ID {reservationId} because the flight is cancelled.");
        }
        if (FlightStatus.Completed == (await _flightRepository.GetByIdAsync(existingReservation.FlightId)).Status)
        {
            throw new CannotBeCancelException($"Cannot cancel reservation with ID {reservationId} because the flight is completed.");
        }
        if (FlightStatus.Boarding == (await _flightRepository.GetByIdAsync(existingReservation.FlightId)).Status)
        {
            throw new CannotBeCancelException($"Cannot cancel reservation with ID {reservationId} because the flight is boarding.");
        }
        if (FlightStatus.Departed == (await _flightRepository.GetByIdAsync(existingReservation.FlightId)).Status)
        {
            throw new CannotBeCancelException($"Cannot cancel reservation with ID {reservationId} because the flight is departed.");
        }
        existingReservation.Status = ReservationStatus.Cancelled;
        existingReservation.CancelReason = cancelReservationDto.Reason;
        existingReservation.UpdatedDate = DateTime.Now;
        // Cancelled reservation releases its seats so they can be sold again.
        CancelActiveTickets(existingReservation);
        await SaveInTransactionAsync();
        return _mapper.Map<ReservationResponseDto>(existingReservation);
    }
    public async Task<ReservationResponseDto> ConfirmReservationAsync(int reservationId)
    {
        if (reservationId <= 0)
        {
            throw new InvalidReservationIdException("Invalid reservation ID.");
        }
        var existingReservation = await GetReservationWithDetailsAsync(reservationId);
        if (existingReservation == null)
        {
            throw new NotFoundException($"Reservation with ID {reservationId} not found.");
        }
        if (existingReservation.Status == ReservationStatus.Confirmed)
        {
            throw new InvalidOperationException($"Reservation with ID {reservationId} is already confirmed.");
        }
        if (FlightStatus.Cancelled == (await _flightRepository.GetByIdAsync(existingReservation.FlightId)).Status)
        {
            throw new CannotConfirmException($"Cannot confirm reservation with ID {reservationId} because the flight is cancelled.");
        }
        if (FlightStatus.Completed == (await _flightRepository.GetByIdAsync(existingReservation.FlightId)).Status)
        {
            throw new CannotConfirmException($"Cannot confirm reservation with ID {reservationId} because the flight is completed.");
        }
        if (existingReservation.Status == ReservationStatus.Cancelled || existingReservation.Status == ReservationStatus.Expired)
        {
            throw new CannotConfirmException($"Reservation with ID {reservationId} is {existingReservation.Status} and cannot be confirmed.");
        }
        existingReservation.Status = ReservationStatus.Confirmed;
        existingReservation.UpdatedDate = DateTime.Now;
        await _genericRepository.UpdateAsync(existingReservation);
        await _genericRepository.SaveChangesAsync();
        return _mapper.Map<ReservationResponseDto>(existingReservation);
    }
    public async Task<ReservationResponseDto> ExpireReservationAsync(int reservationId)
    {
        if (reservationId <= 0)
        {
            throw new InvalidReservationIdException("Invalid reservation ID.");
        }
        var existingReservation = await GetReservationWithDetailsAsync(reservationId);
        if (existingReservation == null)
        {
            throw new NotFoundException($"Reservation with ID {reservationId} not found.");
        }
        if (existingReservation.Status == ReservationStatus.Expired)
        {
            throw new InvalidOperationException($"Reservation with ID {reservationId} is already expired.");
        }
        if (existingReservation.Status == ReservationStatus.Cancelled)
        {
            throw new CannotBeExpireException($"Reservation with ID {reservationId} is cancelled and cannot be expired.");
        }
        if (FlightStatus.Cancelled == (await _flightRepository.GetByIdAsync(existingReservation.FlightId)).Status)
        {
            throw new CannotBeExpireException($"Cannot expire reservation with ID {reservationId} because the flight is cancelled.");
        }
        if (FlightStatus.Completed == (await _flightRepository.GetByIdAsync(existingReservation.FlightId)).Status)
        {
            throw new CannotBeExpireException($"Cannot expire reservation with ID {reservationId} because the flight is completed.");
        }
        if (FlightStatus.Boarding == (await _flightRepository.GetByIdAsync(existingReservation.FlightId)).Status)
        {
            throw new CannotBeExpireException($"Cannot expire reservation with ID {reservationId} because the flight is boarding.");
        }
        existingReservation.Status = ReservationStatus.Expired;
        existingReservation.UpdatedDate = DateTime.Now;
        CancelActiveTickets(existingReservation);
        await SaveInTransactionAsync();
        return _mapper.Map<ReservationResponseDto>(existingReservation);
    }

    // A pending reservation expires when it is not confirmed within PendingReservationLifetime
    // or when its flight has already departed. Its tickets are cancelled so the seats are released.
    public static readonly TimeSpan PendingReservationLifetime = TimeSpan.FromHours(24);

    public async Task<int> ExpireOverdueReservationsAsync()
    {
        var now = DateTime.Now;
        var deadline = now - PendingReservationLifetime;

        var overdue = await _genericRepository.GetAllFilteredAsync(
            r => r.Status == ReservationStatus.Pending &&
                 (r.ReservationDate <= deadline || r.Flight.DepartureTime <= now),
            includeProperties: ReservationIncludes);

        if (overdue.Count == 0)
        {
            return 0;
        }

        foreach (var reservation in overdue)
        {
            reservation.Status = ReservationStatus.Expired;
            reservation.UpdatedDate = now;
            CancelActiveTickets(reservation);
        }
        await SaveInTransactionAsync();
        return overdue.Count;
    }

    private static void CancelActiveTickets(Reservation reservation)
    {
        foreach (var ticket in reservation.Tickets.Where(t => t.Status == TicketStatus.Active))
        {
            ticket.Status = TicketStatus.Cancelled;
            ticket.UpdatedDate = DateTime.Now;
        }
    }

    private async Task SaveInTransactionAsync()
    {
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
