using AutoMapper;
using FlightReservationSystem.Business.Dtos.ReservationDtos;
using FlightReservationSystem.Business.Interfaces;
using FlightReservationSystem.DataAccess.Interfaces;
using FlightReservationSystem.Entity;
using FlightReservationSystem.Entity.Enums;
using FlightReservationSystem.Entity.Models;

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
            throw new ArgumentException("Invalid reservation ID.");
        }
        var existingReservation = await GetReservationWithDetailsAsync(id);
        if (existingReservation == null)
        {
            throw new KeyNotFoundException($"Reservation with ID {id} not found.");
        }
        return _mapper.Map<ReservationResponseDto>(existingReservation);
    }
    public async Task<ReservationResponseDto> CreateReservationAsync(CreateReservationDto createReservationDto)
    {
        if (createReservationDto == null)
            throw new ArgumentNullException(nameof(createReservationDto));
        if (createReservationDto.PassengerId <= 0 || createReservationDto.FlightId <= 0)
            throw new ArgumentException("Invalid passenger or flight ID.");
        var passenger = await _passengerRepository.GetByIdAsync(createReservationDto.PassengerId);
        var flight = await _flightRepository.GetByIdAsync(createReservationDto.FlightId);
        if (passenger == null)
            throw new KeyNotFoundException("Passenger not found.");
        if (flight == null)
            throw new KeyNotFoundException("Flight not found.");
        if (flight.Status != FlightStatus.Scheduled)
        {
            throw new InvalidOperationException("Reservations can only be created for scheduled flights.");
        }

        if (flight.DepartureTime <= DateTime.Now)
        {
            throw new InvalidOperationException("Cannot create a reservation for a flight that has already departed.");
        }
        if (createReservationDto.Tickets == null || createReservationDto.Tickets.Count == 0)
            throw new ArgumentException("At least one ticket is required.");
        var rules = await _flightPriceRuleRepository.FindAsync(r => r.FlightId == createReservationDto.FlightId);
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
                throw new ArgumentException("Seat number cannot be empty.");
            var rule = rules.FirstOrDefault(r => r.ClassType == item.ClassType);
            if (rule == null)
                throw new InvalidOperationException("Price rule not found.");
            var booked = await _ticketRepository.FindAsync( t => t.Reservation.FlightId == createReservationDto.FlightId &&
                t.SeatNumber == item.SeatNumber &&
                t.Status != TicketStatus.Cancelled &&
                t.Reservation.Status != ReservationStatus.Cancelled &&
                t.Reservation.Status != ReservationStatus.Expired);
            if (booked.Any())
            {
                throw new InvalidOperationException( $"Seat {item.SeatNumber} is already booked.");
            }
            if (reservation.Tickets.Any(t => t.SeatNumber == item.SeatNumber))
            {
                throw new InvalidOperationException($"Seat {item.SeatNumber} was entered more than once.");
            }
            reservation.Tickets.Add(new Ticket
            {
                SeatNumber = item.SeatNumber,
                ClassType = item.ClassType,
                BasePrice = rule.BasePrice,
                FinalPrice = rule.BasePrice * (1 - rule.DiscountPercentage / 100m),
                Status = TicketStatus.Active,
                CreatedDate = DateTime.Now
            });
        }
        reservation.TotalPrice = reservation.Tickets.Sum(t => t.FinalPrice);
        await _genericRepository.AddAsync(reservation);
        await _genericRepository.SaveChangesAsync();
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
            throw new ArgumentException("Invalid flight ID.");
        }
        var reservations = await _genericRepository.GetAllFilteredAsync(r => r.FlightId == flightId, includeProperties: ReservationIncludes);
        if (reservations == null || reservations.Count == 0)
        {
            throw new KeyNotFoundException($"No reservations found for flight with ID {flightId}.");
        }
        return _mapper.Map<List<ReservationSummaryDto>>(reservations);
    }
    public async Task<List<ReservationSummaryDto>> GetReservationsByPassengerIdAsync(int passengerId)
    {
        if (passengerId <= 0)
        {
            throw new ArgumentException("Invalid passenger ID.");
        }
        var reservations = await _genericRepository.GetAllFilteredAsync(r => r.PassengerId == passengerId, includeProperties: ReservationIncludes);
        if (reservations == null || reservations.Count == 0)
        {
            throw new KeyNotFoundException($"No reservations found for passenger with ID {passengerId}.");
        }
        return _mapper.Map<List<ReservationSummaryDto>>(reservations);
    }
    public async Task<List<ReservationSummaryDto>> GetReservationsByStatusAsync(ReservationStatus status)
    {
        if (!Enum.IsDefined(typeof(ReservationStatus), status))
        {
            throw new ArgumentException("Invalid reservation status.");
        }
        var reservations = await _genericRepository.GetAllFilteredAsync(r => r.Status == status, includeProperties: ReservationIncludes);
        if (reservations == null || reservations.Count == 0)
        {
            throw new KeyNotFoundException($"No reservations found with status {status}.");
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
            throw new ArgumentException("Reservation code cannot be empty.");
        }
        var reservation = await _genericRepository.GetFirstOrDefaultAsync(r => r.ReservationCode == reservationCode, ReservationIncludes);
        if (reservation == null)
        {
            throw new KeyNotFoundException($"Reservation with code {reservationCode} not found.");
        }
        return _mapper.Map<ReservationResponseDto>(reservation);
    }
    public async Task<ReservationResponseDto> CancelReservationAsync(int reservationId, CancelReservationDto cancelReservationDto)
    {
        if (cancelReservationDto == null || string.IsNullOrWhiteSpace(cancelReservationDto.CancelReason))
        {
            throw new ArgumentException("Cancel reason cannot be empty.");
        }
        var existingReservation = await GetReservationWithDetailsAsync(reservationId);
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
        existingReservation.CancelReason = cancelReservationDto.CancelReason;
        await _genericRepository.UpdateAsync(existingReservation);
        await _genericRepository.SaveChangesAsync();
        return _mapper.Map<ReservationResponseDto>(existingReservation);
    }
    public async Task<ReservationResponseDto> ConfirmReservationAsync(int reservationId)
    {
        if (reservationId <= 0)
        {
            throw new ArgumentException("Invalid reservation ID.");
        }
        var existingReservation = await GetReservationWithDetailsAsync(reservationId);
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
        return _mapper.Map<ReservationResponseDto>(existingReservation);
    }
    public async Task<ReservationResponseDto> ExpireReservationAsync(int reservationId)
    {
        if (reservationId <= 0)
        {
            throw new ArgumentException("Invalid reservation ID.");
        }
        var existingReservation = await GetReservationWithDetailsAsync(reservationId);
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
        return _mapper.Map<ReservationResponseDto>(existingReservation);
    }
}
