using FlightReservationSystem.Business.Interfaces;
using FlightReservationSystem.DataAccess.Interfaces;
using FlightReservationSystem.Entity.Enums;
using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Services;

public class FlightService : IFlightService
{
    private readonly IGenericRepository<Flight> _flightRepository;
    public FlightService(IGenericRepository<Flight> flightRepository)
    {
        _flightRepository = flightRepository;
    }

    public async Task<List<Flight>> GetAllFlightsAsync()
    {
        return await _flightRepository.GetAllAsync();
    }

    public async Task<Flight?> GetFlightByIdAsync(int id)
    {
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
        return existingFlight;
    }
    public async Task<List<Flight>> GetFlightsByAircraftIdAsync(int aircraftId)
    {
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
        return flights;
    }
    public async Task<List<Flight>> GetFlightsByStatusAsync(FlightStatus status)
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
        return flights;
    }
    public async Task<Flight> CreateFlightAsync(Flight flight)
    {
        if (flight.DepartureTime >= flight.ArrivalTime)
        {
            throw new InvalidOperationException("Departure time must be earlier than arrival time.");
        }
        if (flight.DepartureAirportId == flight.ArrivalAirportId)
        {
            throw new InvalidOperationException("Departure and arrival airports cannot be the same.");
        }
        if (!Enum.IsDefined(typeof(FlightStatus), flight.Status))
        {
            throw new InvalidOperationException("Invalid flight status.");
        }
        if (flight.DepartureTime < DateTime.UtcNow)
        {
            throw new InvalidOperationException("Departure time cannot be in the past.");
        }
        if (flight.ArrivalTime < DateTime.UtcNow)
        {
            throw new InvalidOperationException("Arrival time cannot be in the past.");
        }
        if (await _flightRepository.AnyAsync(f => f.FlightNumber == flight.FlightNumber))
        {
            throw new InvalidOperationException($"A flight with number {flight.FlightNumber} already exists.");
        }
        if (await _flightRepository.AnyAsync(f => f.AircraftId == flight.AircraftId &&
            ((flight.DepartureTime >= f.DepartureTime && flight.DepartureTime <= f.ArrivalTime) ||
             (flight.ArrivalTime >= f.DepartureTime && flight.ArrivalTime <= f.ArrivalTime))))
        {
            throw new InvalidOperationException($"The aircraft with ID {flight.AircraftId} is already scheduled for another flight during the specified time.");
        }
        await _flightRepository.AddAsync(flight);
        await _flightRepository.SaveChangesAsync();
        return flight;
    }
    public async Task<Flight> UpdateFlightAsync(Flight flight)
    {
        var existingFlight = await _flightRepository.GetByIdAsync(flight.Id);
        if (existingFlight == null)
        {
            throw new KeyNotFoundException($"Flight with ID {flight.Id} not found.");
        }
        if (flight.DepartureTime >= flight.ArrivalTime)
        {
            throw new InvalidOperationException("Departure time must be earlier than arrival time.");
        }
        if (flight.DepartureAirportId == flight.ArrivalAirportId)
        {
            throw new InvalidOperationException("Departure and arrival airports cannot be the same.");
        }
        if (!Enum.IsDefined(typeof(FlightStatus), flight.Status))
        {
            throw new InvalidOperationException("Invalid flight status.");
        }
        if (flight.DepartureTime < DateTime.UtcNow)
        {
            throw new InvalidOperationException("Departure time cannot be in the past.");
        }
        if (flight.ArrivalTime < DateTime.UtcNow)
        {
            throw new InvalidOperationException("Arrival time cannot be in the past.");
        }
        existingFlight.AircraftId = flight.AircraftId;  //automapper
        existingFlight.DepartureAirportId = flight.DepartureAirportId;
        existingFlight.ArrivalAirportId = flight.ArrivalAirportId;
        existingFlight.DepartureTime = flight.DepartureTime;
        existingFlight.ArrivalTime = flight.ArrivalTime;
        existingFlight.Status = flight.Status;
        await _flightRepository.UpdateAsync(existingFlight);
        await _flightRepository.SaveChangesAsync();
        return existingFlight;
    }
    public async Task DeleteFlightAsync(int id)
    {
        var existingFlight = await _flightRepository.GetByIdAsync(id);
        if (existingFlight == null)
        {
            throw new KeyNotFoundException($"Flight with ID {id} not found.");
        }
        await _flightRepository.DeleteAsync(existingFlight);
        await _flightRepository.SaveChangesAsync();
    }

    public async Task<Flight> CancelFlightAsync(int id)
    {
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
        return existingFlight;
    }
    public async Task<Flight> GetFlightByFlightNumberAsync(string flightNumber)
    {
        var existingFlight = await _flightRepository.FirstOrDefaultAsync(f => f.FlightNumber == flightNumber);
        if (existingFlight == null)
        {
            throw new KeyNotFoundException($"Flight with number {flightNumber} not found.");
        }
        return existingFlight;
    }
    public async Task<List<Flight>> GetFlightsByDateIntervalAsync(DateTime startDate, DateTime endDate)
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
        return flights;
    }
    public async Task<List<Flight>> GetFlightsByStatus(FlightStatus status)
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
        return flights;
    }
    public async Task<List<Flight>> GetAvailableFlightsAsync(DateTime startDate, DateTime endDate)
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
        var flights = await _flightRepository.FindAsync(f => f.DepartureTime >= startDate && f.ArrivalTime <= endDate && f.Status == FlightStatus.Scheduled);
        if (flights == null || flights.Count == 0)
        {
            throw new KeyNotFoundException($"No available flights found between {startDate} and {endDate}.");
        }
        return flights;
    }
    public async Task<List<Flight>> GetAvailableSeatsAsync(int flightId)
    {
        var existingFlight = await _flightRepository.GetByIdAsync(flightId);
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
        return await _flightRepository.FindAsync(f => f.Id == flightId && f.Status == FlightStatus.Scheduled);
    }
    public async Task<Flight> SearchFlights(string flightNumber, int departureAirportId, int arrivalAirportId, DateTime departureDate)
    {
        var existingFlight = await _flightRepository.FirstOrDefaultAsync(f =>
            f.FlightNumber == flightNumber &&
            f.DepartureAirportId == departureAirportId &&
            f.ArrivalAirportId == arrivalAirportId &&
            f.DepartureTime.Date == departureDate.Date);
        if (existingFlight == null)
        {
            throw new KeyNotFoundException($"No flight found with number {flightNumber} from airport ID {departureAirportId} to airport ID {arrivalAirportId} on {departureDate.ToShortDateString()}.");
        }
        return existingFlight;
    }
}
