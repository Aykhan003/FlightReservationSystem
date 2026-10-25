using AutoMapper;
using FlightReservationSystem.Business.Dtos.FlightDtos;
using FlightReservationSystem.Business.Interfaces;
using FlightReservationSystem.DataAccess.Interfaces;
using FlightReservationSystem.Entity.Enums;
using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Services;

public class FlightService : IFlightService
{
    private readonly IGenericRepository<Flight> _flightRepository;
    private readonly IGenericRepository<Aircraft> _aircraftRepository;
    private readonly IMapper _mapper;
    public FlightService(IGenericRepository<Flight> flightRepository,IGenericRepository<Aircraft> aircraftRepository,IMapper mapper)
    {
        _flightRepository = flightRepository;
        _aircraftRepository = aircraftRepository;
        _mapper = mapper;
    }

    public async Task<List<FlightResponseDto>> GetAllFlightsAsync()
    {
        var flights = await _flightRepository.GetAllAsync();
        return _mapper.Map<List<FlightResponseDto>>(flights);
    }

    public async Task<FlightResponseDto> GetFlightByIdAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Invalid flight ID.");
        }
        var existingFlight = await _flightRepository.GetByIdAsync(id);
        if (existingFlight == null)
        {
            throw new KeyNotFoundException($"Flight with ID {id} not found.");
        }
        if (existingFlight.DepartureTime >= existingFlight.ArrivalTime)
        {
            throw new InvalidOperationException("Departure time must be earlier than arrival time.");
        }
        if (existingFlight.DepartureAirportId == existingFlight.ArrivalAirportId)
        {
            throw new InvalidOperationException("Departure and arrival airports cannot be the same.");
        }
        if (!Enum.IsDefined(typeof(FlightStatus), existingFlight.Status))
        {
            throw new InvalidOperationException("Invalid flight status.");
        }
        if (existingFlight.DepartureTime < DateTime.UtcNow)
        {
            throw new InvalidOperationException("Departure time cannot be in the past.");
        }
        if (existingFlight.ArrivalTime < DateTime.UtcNow)
        {
            throw new InvalidOperationException("Arrival time cannot be in the past.");
        }
        return _mapper.Map<FlightResponseDto>(existingFlight);
    }
    public async Task<List<FlightResponseDto>> GetFlightsByAircraftIdAsync(int aircraftId)
    {
        if (aircraftId <= 0)
        {
            throw new ArgumentException("Invalid aircraft ID.");
        }
        var flights = await _flightRepository.GetAllFilteredAsync(f => f.AircraftId == aircraftId);
        if (flights == null || flights.Count == 0)
        {
            throw new KeyNotFoundException($"No flights found for Aircraft ID {aircraftId}.");
        }
        if (flights.Any(f => f.DepartureTime >= f.ArrivalTime))
        {
            throw new InvalidOperationException("One or more flights have departure time later than arrival time.");
        }
        if (flights.Any(f => f.DepartureAirportId == f.ArrivalAirportId))
        {
            throw new InvalidOperationException("One or more flights have the same departure and arrival airports.");
        }
        if (flights.Any(f => !Enum.IsDefined(typeof(FlightStatus), f.Status)))
        {
            throw new InvalidOperationException("One or more flights have an invalid status.");
        }
        return _mapper.Map<List<FlightResponseDto>>(flights);
    }
    public async Task<List<FlightResponseDto>> GetFlightsByStatusAsync(FlightStatus status)
    {
        if (!Enum.IsDefined(typeof(FlightStatus), status))
        {
            throw new ArgumentException("Invalid flight status.");
        }
        if (status == FlightStatus.Cancelled)
        {
            throw new InvalidOperationException("Cannot retrieve flights with Cancelled status.");
        }
        if (status == FlightStatus.Completed)
        {
            throw new InvalidOperationException("Cannot retrieve flights with Completed status.");
        }
        if (status == FlightStatus.Scheduled && DateTime.UtcNow > DateTime.UtcNow.AddDays(30))
        {
            throw new InvalidOperationException("Cannot retrieve flights scheduled more than 30 days in advance.");
        }
        var flights = await _flightRepository.GetAllFilteredAsync(f => f.Status == status);
        if (flights == null || flights.Count == 0)
        {
            throw new KeyNotFoundException($"No flights found with status {status}.");
        }
        if (flights.Any(f => f.DepartureTime >= f.ArrivalTime))
        {
            throw new InvalidOperationException("One or more flights have departure time later than arrival time.");
        }
        return _mapper.Map<List<FlightResponseDto>>(flights);
    }
    public async Task<FlightResponseDto> CreateFlightAsync(CreateFlightDto createFlightDto)
    {
        if (createFlightDto.DepartureTime >= createFlightDto.ArrivalTime)
        {
            throw new InvalidOperationException("Departure time must be earlier than arrival time.");
        }
        if (createFlightDto.DepartureAirportId == createFlightDto.ArrivalAirportId)
        {
            throw new InvalidOperationException("Departure and arrival airports cannot be the same.");
        }
        if (createFlightDto.DepartureTime < DateTime.UtcNow)
        {
            throw new InvalidOperationException("Departure time cannot be in the past.");
        }
        if (createFlightDto.ArrivalTime < DateTime.UtcNow)
        {
            throw new InvalidOperationException("Arrival time cannot be in the past.");
        }
        if (await _flightRepository.AnyAsync(f => f.FlightNumber == createFlightDto.FlightNumber))
        {
            throw new InvalidOperationException($"A flight with number {createFlightDto.FlightNumber} already exists.");
        }
        if (await _flightRepository.AnyAsync(f => f.AircraftId == createFlightDto.AircraftId && f.Status != FlightStatus.Cancelled &&
                 createFlightDto.DepartureTime < f.ArrivalTime &&
                 createFlightDto.ArrivalTime > f.DepartureTime))
        {
            throw new InvalidOperationException(
                "The aircraft is already scheduled for another flight during this time.");
        }
        var flight = _mapper.Map<Flight>(createFlightDto);
        var aircraft = await _aircraftRepository.GetByIdAsync(createFlightDto.AircraftId);
        if (aircraft == null)
        {
            throw new KeyNotFoundException($"Aircraft with ID {createFlightDto.AircraftId} not found.");
        }
        if (aircraft.Status == AircraftStatus.Maintenance)
        {
            throw new InvalidOperationException("Cannot schedule a flight for an aircraft that is under maintenance.");
        }
        await _flightRepository.AddAsync(flight);
        await _flightRepository.SaveChangesAsync();
        return _mapper.Map<FlightResponseDto>(flight);
    }
    public async Task<FlightResponseDto> UpdateFlightAsync(int id, UpdateFlightDto updateFlightDto)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Invalid flight ID.");
        }
        var existingFlight = await _flightRepository.GetByIdAsync(id);
        if (existingFlight == null)
        {
            throw new KeyNotFoundException($"Flight with ID {id} not found.");
        }
        if (updateFlightDto.DepartureTime >= updateFlightDto.ArrivalTime)
        {
            throw new InvalidOperationException("Departure time must be earlier than arrival time.");
        }
        if (updateFlightDto.DepartureAirportId == updateFlightDto.ArrivalAirportId)
        {
            throw new InvalidOperationException("Departure and arrival airports cannot be the same.");
        }
        if (updateFlightDto.DepartureTime < DateTime.UtcNow)
        {
            throw new InvalidOperationException("Departure time cannot be in the past.");
        }
        if (updateFlightDto.ArrivalTime < DateTime.UtcNow)
        {
            throw new InvalidOperationException("Arrival time cannot be in the past.");
        }
        if (await _flightRepository.AnyAsync(f =>f.Id != id &&f.AircraftId == updateFlightDto.AircraftId && f.Status != FlightStatus.Cancelled &&
                 updateFlightDto.DepartureTime < f.ArrivalTime &&
                 updateFlightDto.ArrivalTime > f.DepartureTime))
        {
            throw new InvalidOperationException(
                "The aircraft is already scheduled for another flight during this time.");
        }
        var aircraft = await _aircraftRepository.GetByIdAsync(updateFlightDto.AircraftId);
        if (aircraft == null)
        {
            throw new KeyNotFoundException($"Aircraft with ID {updateFlightDto.AircraftId} not found.");
        }
        if (aircraft.Status == AircraftStatus.Maintenance)
        {
            throw new InvalidOperationException("Cannot schedule a flight for an aircraft that is under maintenance.");
        }
        _mapper.Map(updateFlightDto, existingFlight);
        await _flightRepository.UpdateAsync(existingFlight);
        await _flightRepository.SaveChangesAsync();
        return _mapper.Map<FlightResponseDto>(existingFlight);
    }
    public async Task DeleteFlightAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Invalid flight ID.");
        }
        var existingFlight = await _flightRepository.GetByIdAsync(id);
        if (existingFlight == null)
        {
            throw new KeyNotFoundException($"Flight with ID {id} not found.");
        }
        await _flightRepository.DeleteAsync(existingFlight);
        await _flightRepository.SaveChangesAsync();
    }

    public async Task<FlightResponseDto> CancelFlightAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Invalid flight ID.");
        }
        var existingFlight = await _flightRepository.GetByIdAsync(id);
        if (existingFlight == null)
        {
            throw new KeyNotFoundException($"Flight with ID {id} not found.");
        }
        if (existingFlight.Status == FlightStatus.Completed)
        {
            throw new InvalidOperationException("Cannot cancel a completed flight.");
        }
        if (existingFlight.Status == FlightStatus.Departed)
        {
            throw new InvalidOperationException("Cannot cancel a flight that is already departed.");
        }
        if (existingFlight.Status == FlightStatus.Cancelled)
        {
            throw new InvalidOperationException("Flight is already cancelled.");
        }
        existingFlight.Status = FlightStatus.Cancelled;
        await _flightRepository.UpdateAsync(existingFlight);
        await _flightRepository.SaveChangesAsync();
        return _mapper.Map<FlightResponseDto>(existingFlight);
    }
    public async Task<FlightResponseDto> GetFlightByFlightNumberAsync(string flightNumber)
    {
        if (string.IsNullOrWhiteSpace(flightNumber))
        {
            throw new ArgumentException("Flight number cannot be empty.");
        }
        var existingFlight = await _flightRepository.FirstOrDefaultAsync(f => f.FlightNumber == flightNumber);
        if (existingFlight == null)
        {
            throw new KeyNotFoundException($"Flight with number {flightNumber} not found.");
        }
        return _mapper.Map<FlightResponseDto>(existingFlight);
    }
    public async Task<List<FlightResponseDto>> GetFlightsByDateIntervalAsync(DateTime startDate, DateTime endDate)
    {
        if (startDate >= endDate)
        {
            throw new InvalidOperationException("Start date must be earlier than end date.");
        }
        if (startDate < DateTime.UtcNow)
        {
            throw new InvalidOperationException("Start date cannot be in the past.");
        }
        if (endDate < DateTime.UtcNow)
        {
            throw new InvalidOperationException("End date cannot be in the past.");
        }
        var flights = await _flightRepository.FindAsync(f => f.DepartureTime >= startDate && f.ArrivalTime <= endDate);
        if (flights == null || flights.Count == 0)
        {
            throw new KeyNotFoundException($"No flights found between {startDate} and {endDate}.");
        }
        return _mapper.Map<List<FlightResponseDto>>(flights);
    }
    public async Task<List<FlightResponseDto>> GetFlightsByStatus(FlightStatus status)
    {
        if (!Enum.IsDefined(typeof(FlightStatus), status))
        {
            throw new ArgumentException("Invalid flight status.");
        }
        var flights = await _flightRepository.FindAsync(f => f.Status == status);
        if (flights == null || flights.Count == 0)
        {
            throw new KeyNotFoundException($"No flights found with status {status}.");
        }
        if (flights.Any(f => f.DepartureTime >= f.ArrivalTime))
        {
            throw new InvalidOperationException("One or more flights have departure time later than arrival time.");
        }
        return _mapper.Map<List<FlightResponseDto>>(flights);
    }
    public async Task<List<AvailableFlightResponseDto>> GetAvailableFlightsAsync(DateTime startDate, DateTime endDate)
    {
        if (startDate >= endDate)
        {
            throw new InvalidOperationException("Start date must be earlier than end date.");
        }
        if (startDate < DateTime.UtcNow)
        {
            throw new InvalidOperationException("Start date cannot be in the past.");
        }
        if (endDate < DateTime.UtcNow)
        {
            throw new InvalidOperationException("End date cannot be in the past.");
        }
        var flights = await _flightRepository.GetAllFilteredAsync(f => f.DepartureTime >= startDate && f.ArrivalTime <= endDate && f.Status == FlightStatus.Scheduled, includeProperties: "DepartureAirport,ArrivalAirport");
        if (flights == null || flights.Count == 0)
        {
            throw new KeyNotFoundException($"No available flights found between {startDate} and {endDate}.");
        }
        return _mapper.Map<List<AvailableFlightResponseDto>>(flights);
    }
    public async Task<List<AvailableFlightResponseDto>> GetAvailableSeatsAsync(int flightId)
    {
        if (flightId <= 0)
        {
            throw new ArgumentException("Invalid flight ID.");
        }
        var flight = await _flightRepository.GetAllFilteredAsync(f => f.Id == flightId, includeProperties: "DepartureAirport,ArrivalAirport,Aircraft,Reservations,Tickets,FlightPriceRules");
        var existingFlight = flight.FirstOrDefault();
        if (existingFlight == null)
        {
            throw new KeyNotFoundException($"Flight with ID {flightId} not found.");
        }
        if (existingFlight.Status != FlightStatus.Scheduled)
        {
            throw new InvalidOperationException("Cannot get available seats for a flight that is not scheduled.");
        }
        if (existingFlight.DepartureTime < DateTime.UtcNow)
        {
            throw new InvalidOperationException("Cannot get available seats for a flight that has already departed.");
        }
        var tickets = existingFlight.Reservations
            .Where(r => r.Status != ReservationStatus.Cancelled &&
                        r.Status != ReservationStatus.Expired)
            .SelectMany(r => r.Tickets)
            .Where(t => t.Status != TicketStatus.Cancelled)
            .ToList(); int availableBusinessSeats =
        existingFlight.Aircraft.BusinessClassSeats - tickets.Count(t => t.ClassType == ClassType.Business);
        int availableEconomySeats = 
        existingFlight.Aircraft.EconomyClassSeats - tickets.Count(t => t.ClassType == ClassType.Economy);
        var prices = existingFlight.FlightPriceRules
       .Select(p => p.BasePrice * (1 - p.DiscountPercentage / 100m))
       .ToList();
        decimal minimumPrice = prices.Any() ? prices.Min() : 0m;
        return _mapper.Map<List<AvailableFlightResponseDto>>(new List<Flight> { existingFlight });
    }
    public async Task<AvailableFlightResponseDto> SearchFlights(FlightSearchDto searchDto)
    {
        var existingFlight = await _flightRepository.GetAllFilteredAsync(f =>
            f.DepartureAirport.Code == searchDto.DepartureAirportCode &&
            f.ArrivalAirport.Code == searchDto.ArrivalAirportCode &&
            f.DepartureTime.Date == searchDto.DepartureDate.Date);
        if (!existingFlight.Any())
        {
            throw new KeyNotFoundException($"No flight found with from airport code {searchDto.DepartureAirportCode} to airport code {searchDto.ArrivalAirportCode} on {searchDto.DepartureDate.ToShortDateString()}.");
        }
        var flight = existingFlight.First();
        return _mapper.Map<AvailableFlightResponseDto>(flight);
    }
}
