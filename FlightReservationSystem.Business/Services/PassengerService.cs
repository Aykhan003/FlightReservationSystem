using AutoMapper;
using FlightReservationSystem.Business.Dtos.PassengerDtos;
using FlightReservationSystem.Business.Dtos.ReservationDtos;
using FlightReservationSystem.Business.Dtos.TicketDtos;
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
    private readonly IMapper _mapper;
    public PassengerService(IGenericRepository<Passenger> genericRepository, IGenericRepository<Reservation> reservationRepository, IGenericRepository<Ticket> ticketRepository, IMapper mapper)
    {
        _genericRepository = genericRepository;
        _reservationRepository = reservationRepository;
        _ticketRepository = ticketRepository;
        _mapper = mapper;
    }

    public async Task<List<PassengerResponseDto>> GetAllPassengersAsync()
    {
        var passengers = await _genericRepository.GetAllAsync();
        return _mapper.Map<List<PassengerResponseDto>>(passengers);
    }

    public async Task<PassengerResponseDto> GetPassengerByIdAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Invalid passenger ID.");
        }
        var existingPassenger = await _genericRepository.GetByIdAsync(id);
        if (existingPassenger == null)
        {
            throw new KeyNotFoundException($"Passenger with ID {id} not found.");
        }
        return _mapper.Map<PassengerResponseDto>(existingPassenger);
    }

    public async Task<PassengerResponseDto> CreatePassengerAsync(CreatePassengerDto createPassengerDto)
    {
        if (createPassengerDto == null)
        {
            throw new ArgumentNullException(nameof(createPassengerDto), "Passenger data cannot be null.");
        }
        if (string.IsNullOrWhiteSpace(createPassengerDto.FullName) || string.IsNullOrWhiteSpace(createPassengerDto.PassportNumber) || string.IsNullOrWhiteSpace(createPassengerDto.Email))
        {
            throw new ArgumentException("Passenger full name, passport number, and email cannot be empty.");
        }
        if (!createPassengerDto.Email.Contains("@"))
        {
            throw new ArgumentException("Passenger email must be a valid email address.");
        }
        if (createPassengerDto.DateOfBirth >= DateTime.Now)
        {
            throw new ArgumentException("Passenger date of birth must be in the past.");
        }
        if (await _genericRepository.AnyAsync(p => p.PassportNumber == createPassengerDto.PassportNumber))
        {
            throw new InvalidOperationException($"Passenger with passport number {createPassengerDto.PassportNumber} already exists.");
        }
        if (await _genericRepository.AnyAsync(p => p.Email == createPassengerDto.Email))
        {
            throw new InvalidOperationException($"Passenger with email {createPassengerDto.Email} already exists.");
        }
        var passenger = _mapper.Map<Passenger>(createPassengerDto);
        await _genericRepository.AddAsync(passenger);
        await _genericRepository.SaveChangesAsync();
        return _mapper.Map<PassengerResponseDto>(passenger);
    }
    public async Task<PassengerResponseDto> UpdatePassengerAsync(int id,UpdatePassengerDto updatePassengerDto)
    {
        if (updatePassengerDto == null)
        {
            throw new ArgumentNullException(nameof(updatePassengerDto), "Passenger data cannot be null.");
        }
        if (id <= 0)
        {
            throw new ArgumentException("Invalid passenger ID.");
        }
        var existingPassenger = await _genericRepository.GetByIdAsync(id);
        if (existingPassenger == null)
        {
            throw new KeyNotFoundException($"Passenger with ID {id} not found.");
        }
        if (string.IsNullOrWhiteSpace(updatePassengerDto.FullName) || string.IsNullOrWhiteSpace(updatePassengerDto.Email))
        {
            throw new ArgumentException("Passenger full name and email cannot be empty.");
        }
        if (!updatePassengerDto.Email.Contains("@"))
        {
            throw new ArgumentException("Passenger email must be a valid email address.");
        }
        if (updatePassengerDto.Email != existingPassenger.Email)
        {
            var passengerWithSameEmail = (await _genericRepository.FindAsync(p => p.Email == updatePassengerDto.Email && p.Id != id)).FirstOrDefault();
            if (passengerWithSameEmail != null)
            {
                throw new InvalidOperationException($"Passenger with email {updatePassengerDto.Email} already exists.");
            }
        }
        if (updatePassengerDto.DateOfBirth != existingPassenger.DateOfBirth)
        {
            throw new InvalidOperationException("Passenger date of birth cannot be changed.");
        }
        _mapper.Map(updatePassengerDto, existingPassenger);
        await _genericRepository.UpdateAsync(existingPassenger);
        await _genericRepository.SaveChangesAsync();
        return _mapper.Map<PassengerResponseDto>(existingPassenger);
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

    public async Task<PassengerResponseDto> GetPassengerByPassportNumberAsync(string passportNumber)
    {
        if (string.IsNullOrWhiteSpace(passportNumber))
        {
            throw new ArgumentException("Passport number cannot be empty.");
        }
        var passenger = await _genericRepository.FirstOrDefaultAsync(p => p.PassportNumber == passportNumber);
        if (passenger == null)
        {
            throw new KeyNotFoundException($"Passenger with passport number {passportNumber} not found.");
        }
        return _mapper.Map<PassengerResponseDto>(passenger);
    }

    public async Task<List<ReservationResponseDto>> GetPassengerReservationsAsync(int passengerId)
    {
        if (passengerId <= 0)
        {
            throw new ArgumentException("Invalid passenger ID.");
        }
        var passenger = await _genericRepository.GetByIdAsync(passengerId);
        if (passenger == null)
        {
            throw new KeyNotFoundException($"Passenger with ID {passengerId} not found.");
        }
        var reservations = await _reservationRepository.GetAllFilteredAsync(r => r.PassengerId == passengerId, includeProperties : "Passenger,Flight,Tickets");
        if (reservations == null || reservations.Count == 0)
        {
            throw new KeyNotFoundException($"No reservations found for passenger with ID {passengerId}.");
        }
        return _mapper.Map<List<ReservationResponseDto>>(reservations);
    }

    public async Task<List<TicketResponseDto>> GetPassengerTicketsAsync(int passengerId)
    {
        if (passengerId <= 0)
        {
            throw new ArgumentException("Invalid passenger ID.");
        }
        var passenger = await _genericRepository.GetByIdAsync(passengerId);
        if (passenger == null)
        {
            throw new KeyNotFoundException($"Passenger with ID {passengerId} not found.");
        }
        var reservations = await _reservationRepository.GetAllFilteredAsync(r => r.PassengerId == passengerId);
        var reservationIds = reservations.Select(r => r.Id).ToList();
        var tickets = await _ticketRepository.GetAllFilteredAsync(t => reservationIds.Contains(t.ReservationId), includeProperties: "Reservation.Flight");
        if (tickets.Count == 0)
        {
            throw new KeyNotFoundException($"No tickets found for passenger with ID {passengerId}.");
        }
        return _mapper.Map<List<TicketResponseDto>>(tickets);
    }

    public async Task<List<PassengerResponseDto>> SearchPassengersAsync(string searchTerm)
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
        return _mapper.Map<List<PassengerResponseDto>>(passengers);
    }

}
