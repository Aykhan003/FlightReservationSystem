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
    public async Task<List<Reservation>> GetAllReservationsAsync()
    {
        return await _genericRepository.GetAllAsync();
    }
    public async Task<ReservationResponseDto?> GetReservationByIdAsync(int id)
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
        if (createReservationDto.Tickets == null || createReservationDto.Tickets.Count == 0)
            throw new ArgumentException("At least one ticket is required.");
        var rules = await _flightPriceRuleRepository.FindAsync(r => r.FlightId == createReservationDto.FlightId);
        var reservation = new Reservation
        {
            PassengerId = createReservationDto.PassengerId,
            FlightId = createReservationDto.FlightId,
            ReservationCode = Guid.NewGuid().ToString("N")[..10].ToUpper(),
            ReservationDate = DateTime.Now,
            Status = ReservationStatus.Pending
        };

        foreach (var item in createReservationDto.Tickets)
        {
            if (string.IsNullOrWhiteSpace(item.SeatNumber))
                throw new ArgumentException("Seat number cannot be empty.");
            var rule = rules.FirstOrDefault(r => r.ClassType == item.ClassType);
            if (rule == null)
                throw new InvalidOperationException("Price rule not found.");
            var booked = await _ticketRepository.FindAsync(
                t => t.Reservation.FlightId == createReservationDto.FlightId &&
                     t.SeatNumber == item.SeatNumber);
            if (booked.Any())
                throw new InvalidOperationException( $"Seat {item.SeatNumber} is already booked.");
            reservation.Tickets.Add(new Ticket
            {
                SeatNumber = item.SeatNumber,
                ClassType = item.ClassType,
                BasePrice = rule.BasePrice,
                FinalPrice = rule.BasePrice * (1 - rule.DiscountPercentage / 100m),
                Status = TicketStatus.Active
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
        if (string.IsNullOrWhiteSpace(updateReservationDto.ReservationCode))
        {
            throw new ArgumentException("Reservation code cannot be empty.");
        }
        if (await _genericRepository.AnyAsync(r => r.ReservationCode == updateReservationDto.ReservationCode && r.Id != updateReservationDto.Id))
        {
            throw new InvalidOperationException($"Reservation with code {updateReservationDto.ReservationCode} already exists.");
        }
        if (await _flightRepository.AnyAsync(f => f.Id == updateReservationDto.FlightId))
        {
            throw new ArgumentException("Flight not found.");
        }
        if (await _passengerRepository.AnyAsync(p => p.Id == updateReservationDto.PassengerId))
        {
            throw new ArgumentException("Passenger not found.");
        }
        if (updateReservationDto.Status != ReservationStatus.Confirmed && updateReservationDto.Status != ReservationStatus.Cancelled && updateReservationDto.Status != ReservationStatus.Pending)
        {
            throw new ArgumentException("Invalid reservation status.");
        }
        if (updateReservationDto.FlightId <= 0 || updateReservationDto.PassengerId <= 0)
        {
            throw new ArgumentException("Flight ID and Passenger ID must be positive.");
        }
        if (updateReservationDto.TotalPrice < 0)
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
