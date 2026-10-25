using AutoMapper;
using FlightReservationSystem.Business.Dtos.FlightDtos;
using FlightReservationSystem.Business.Dtos.ForAllDtos;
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

    private const string FlightIncludes = "Aircraft,DepartureAirport,ArrivalAirport";

    private async Task<Flight> GetFlightWithDetailsAsync(int id)
    {
        return await _flightRepository.GetFirstOrDefaultAsync(f => f.Id == id, FlightIncludes);
    }

    public async Task<PagedResultDto<FlightResponseDto>> GetFlightsPagedAsync(int pageNumber, int pageSize)
    {
        if (pageNumber <= 0)
        {
            throw new ArgumentException("Page number must be positive.");
        }
        if (pageSize <= 0 || pageSize > 100)
        {
            throw new ArgumentException("Page size must be between 1 and 100.");
        }
        var (items, totalCount) = await _flightRepository.GetPagedAsync(
            pageNumber,
            pageSize,
            orderBy: q => q.OrderBy(f => f.DepartureTime).ThenBy(f => f.Id),
            includeProperties: FlightIncludes);

        return new PagedResultDto<FlightResponseDto>
        {
            Items = _mapper.Map<List<FlightResponseDto>>(items),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<List<FlightResponseDto>> GetAllFlightsAsync()
    {
        var flights = await _flightRepository.GetAllFilteredAsync(includeProperties: FlightIncludes);
        return _mapper.Map<List<FlightResponseDto>>(flights);
    }

    public async Task<FlightResponseDto> GetFlightByIdAsync(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Invalid flight ID.");
        }
        var existingFlight = await GetFlightWithDetailsAsync(id);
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
        if (existingFlight.DepartureTime < DateTime.Now)
        {
            throw new InvalidOperationException("Departure time cannot be in the past.");
        }
        if (existingFlight.ArrivalTime < DateTime.Now)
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
        var flights = await _flightRepository.GetAllFilteredAsync(f => f.AircraftId == aircraftId, includeProperties: FlightIncludes);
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
        if (status == FlightStatus.Scheduled && DateTime.Now > DateTime.Now.AddDays(30))
        {
            throw new InvalidOperationException("Cannot retrieve flights scheduled more than 30 days in advance.");
        }
        var flights = await _flightRepository.GetAllFilteredAsync(f => f.Status == status, includeProperties: FlightIncludes);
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
        if (createFlightDto.DepartureTime < DateTime.Now)
        {
            throw new InvalidOperationException("Departure time cannot be in the past.");
        }
        if (createFlightDto.ArrivalTime < DateTime.Now)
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
        return _mapper.Map<FlightResponseDto>(await GetFlightWithDetailsAsync(flight.Id));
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
        if (updateFlightDto.DepartureTime < DateTime.Now)
        {
            throw new InvalidOperationException("Departure time cannot be in the past.");
        }
        if (updateFlightDto.ArrivalTime < DateTime.Now)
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
        return _mapper.Map<FlightResponseDto>(await GetFlightWithDetailsAsync(existingFlight.Id));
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
        var existingFlight = await _flightRepository.GetFirstOrDefaultAsync(f => f.Id == id, "Reservations.Tickets");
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
        var now = DateTime.Now;
        existingFlight.Status = FlightStatus.Cancelled;
        existingFlight.UpdatedDate = now;

        // A cancelled flight cancels its open reservations and their tickets.
        foreach (var reservation in existingFlight.Reservations
                     .Where(r => r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Confirmed))
        {
            reservation.Status = ReservationStatus.Cancelled;
            reservation.CancelReason = "Flight cancelled";
            reservation.UpdatedDate = now;

            foreach (var ticket in reservation.Tickets.Where(t => t.Status == TicketStatus.Active))
            {
                ticket.Status = TicketStatus.Cancelled;
                ticket.UpdatedDate = now;
            }
        }

        await _flightRepository.BeginTransactionAsync();
        try
        {
            await _flightRepository.SaveChangesAsync();
            await _flightRepository.CommitTransactionAsync();
        }
        catch
        {
            await _flightRepository.RollbackTransactionAsync();
            throw;
        }
        return _mapper.Map<FlightResponseDto>(await GetFlightWithDetailsAsync(existingFlight.Id));
    }
    public async Task<FlightResponseDto> GetFlightByFlightNumberAsync(string flightNumber)
    {
        if (string.IsNullOrWhiteSpace(flightNumber))
        {
            throw new ArgumentException("Flight number cannot be empty.");
        }
        var existingFlight = await _flightRepository.GetFirstOrDefaultAsync(f => f.FlightNumber == flightNumber, FlightIncludes);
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
        if (startDate < DateTime.Now)
        {
            throw new InvalidOperationException("Start date cannot be in the past.");
        }
        if (endDate < DateTime.Now)
        {
            throw new InvalidOperationException("End date cannot be in the past.");
        }
        var flights = await _flightRepository.GetAllFilteredAsync(f => f.DepartureTime >= startDate && f.ArrivalTime <= endDate, includeProperties: FlightIncludes);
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
        var flights = await _flightRepository.GetAllFilteredAsync(f => f.Status == status, includeProperties: FlightIncludes);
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
    private const string AvailabilityIncludes = "DepartureAirport,ArrivalAirport,Aircraft,Reservations.Tickets,FlightPriceRules";

    // Builds the availability DTO from a flight loaded with AvailabilityIncludes.
    private AvailableFlightResponseDto BuildAvailableFlightDto(Flight flight, ClassType? classType = null)
    {
        var activeTickets = flight.Reservations
            .Where(r => r.Status != ReservationStatus.Cancelled &&
                        r.Status != ReservationStatus.Expired)
            .SelectMany(r => r.Tickets)
            .Where(t => t.Status != TicketStatus.Cancelled)
            .ToList();

        var dto = _mapper.Map<AvailableFlightResponseDto>(flight);

        var businessRule = flight.FlightPriceRules.FirstOrDefault(p => p.ClassType == ClassType.Business);
        var economyRule = flight.FlightPriceRules.FirstOrDefault(p => p.ClassType == ClassType.Economy);

        dto.AvailableBusinessSeats = Math.Max(0,
            GetClassCapacity(flight.Aircraft, ClassType.Business, businessRule)
            - activeTickets.Count(t => t.ClassType == ClassType.Business));
        dto.AvailableEconomySeats = Math.Max(0,
            GetClassCapacity(flight.Aircraft, ClassType.Economy, economyRule)
            - activeTickets.Count(t => t.ClassType == ClassType.Economy));

        var prices = flight.FlightPriceRules
            .Where(p => classType == null || p.ClassType == classType)
            .Select(p => p.BasePrice * (1 - p.DiscountPercentage / 100m))
            .ToList();
        dto.MinimumPrice = prices.Any() ? prices.Min() : 0m;

        return dto;
    }

    public async Task<List<AvailableFlightResponseDto>> GetAvailableFlightsAsync(DateTime startDate, DateTime endDate)
    {
        if (startDate >= endDate)
        {
            throw new InvalidOperationException("Start date must be earlier than end date.");
        }
        if (startDate < DateTime.Now)
        {
            throw new InvalidOperationException("Start date cannot be in the past.");
        }
        if (endDate < DateTime.Now)
        {
            throw new InvalidOperationException("End date cannot be in the past.");
        }
        var flights = await _flightRepository.GetAllFilteredAsync(
            f => f.DepartureTime >= startDate && f.ArrivalTime <= endDate && f.Status == FlightStatus.Scheduled,
            includeProperties: AvailabilityIncludes);
        if (flights == null || flights.Count == 0)
        {
            throw new KeyNotFoundException($"No available flights found between {startDate} and {endDate}.");
        }
        return flights.Select(f => BuildAvailableFlightDto(f)).ToList();
    }
    public async Task<List<AvailableFlightResponseDto>> GetAvailableSeatsAsync(int flightId)
    {
        if (flightId <= 0)
        {
            throw new ArgumentException("Invalid flight ID.");
        }
        var flights = await _flightRepository.GetAllFilteredAsync(f => f.Id == flightId, includeProperties: AvailabilityIncludes);
        var existingFlight = flights.FirstOrDefault();
        if (existingFlight == null)
        {
            throw new KeyNotFoundException($"Flight with ID {flightId} not found.");
        }
        if (existingFlight.Status != FlightStatus.Scheduled)
        {
            throw new InvalidOperationException("Cannot get available seats for a flight that is not scheduled.");
        }
        if (existingFlight.DepartureTime < DateTime.Now)
        {
            throw new InvalidOperationException("Cannot get available seats for a flight that has already departed.");
        }
        return new List<AvailableFlightResponseDto> { BuildAvailableFlightDto(existingFlight) };
    }
    public async Task<List<AvailableFlightResponseDto>> SearchFlights(FlightSearchDto searchDto)
    {
        if (searchDto == null)
        {
            throw new ArgumentNullException(nameof(searchDto));
        }
        if (string.IsNullOrWhiteSpace(searchDto.DepartureAirportCode) || string.IsNullOrWhiteSpace(searchDto.ArrivalAirportCode))
        {
            throw new ArgumentException("Departure and arrival airport codes are required.");
        }
        if (searchDto.MinPrice.HasValue && searchDto.MaxPrice.HasValue && searchDto.MinPrice > searchDto.MaxPrice)
        {
            throw new ArgumentException("Minimum price cannot be greater than maximum price.");
        }

        var departureDay = searchDto.DepartureDate.Date;
        var nextDay = departureDay.AddDays(1);

        var flights = await _flightRepository.GetAllFilteredAsync(f =>
            f.DepartureAirport.Code == searchDto.DepartureAirportCode &&
            f.ArrivalAirport.Code == searchDto.ArrivalAirportCode &&
            f.DepartureTime >= departureDay && f.DepartureTime < nextDay &&
            f.Status == FlightStatus.Scheduled,
            includeProperties: AvailabilityIncludes);

        var results = flights
            .Where(f => f.FlightPriceRules.Any(p => p.ClassType == searchDto.ClassType))
            .Select(f => BuildAvailableFlightDto(f, searchDto.ClassType))
            .Where(d => searchDto.ClassType == ClassType.Business
                ? d.AvailableBusinessSeats > 0
                : d.AvailableEconomySeats > 0)
            .Where(d => !searchDto.MinPrice.HasValue || d.MinimumPrice >= searchDto.MinPrice.Value)
            .Where(d => !searchDto.MaxPrice.HasValue || d.MinimumPrice <= searchDto.MaxPrice.Value)
            .OrderBy(d => d.MinimumPrice)
            .ThenBy(d => d.DepartureTime)
            .ToList();

        if (results.Count == 0)
        {
            throw new KeyNotFoundException($"No {searchDto.ClassType} flight found from {searchDto.DepartureAirportCode} to {searchDto.ArrivalAirportCode} on {departureDay.ToShortDateString()} matching the given criteria.");
        }
        return results;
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
}
