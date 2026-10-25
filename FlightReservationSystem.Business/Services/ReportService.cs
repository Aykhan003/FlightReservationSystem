
using FlightReservationSystem.Business.Dtos.ForAllDtos;
using FlightReservationSystem.Business.Interfaces;
using FlightReservationSystem.DataAccess.Interfaces;
using FlightReservationSystem.Entity;
using FlightReservationSystem.Entity.Enums;
using FlightReservationSystem.Entity.Models;
using System.Linq.Expressions;

namespace FlightReservationSystem.Business.Services;

public class ReportService : IReportService
{
    private readonly IGenericRepository<Ticket> _ticketRepository;
    private readonly IGenericRepository<Flight> _flightRepository;
    private readonly IGenericRepository<FlightPriceRule> _flightPriceRuleRepository;
    public ReportService(
        IGenericRepository<Ticket> ticketRepository,
        IGenericRepository<Flight> flightRepository,
        IGenericRepository<FlightPriceRule> flightPriceRuleRepository)
    {
        _ticketRepository = ticketRepository;
        _flightRepository = flightRepository;
        _flightPriceRuleRepository = flightPriceRuleRepository;
    }
    public async Task<decimal> CalculateTicketPriceAsync( int flightId,ClassType classType)
    {
        if (flightId <= 0)
            throw new ArgumentException("Invalid flight ID.");

        var priceRule = await _flightPriceRuleRepository.FirstOrDefaultAsync(
            x => x.FlightId == flightId && x.ClassType == classType);

        if (priceRule == null)
            throw new KeyNotFoundException("Flight price rule not found.");

        return priceRule.BasePrice;
    }
    public async Task<decimal> ApplyDiscountAsync(int flightId, ClassType classType)
    {
        if (flightId <= 0)
            throw new ArgumentException("Invalid flight ID.");

        var priceRule = await _flightPriceRuleRepository.FirstOrDefaultAsync(
            x => x.FlightId == flightId && x.ClassType == classType);

        if (priceRule == null)
            throw new KeyNotFoundException("Flight price rule not found.");

        if (priceRule.DiscountPercentage < 0 ||
            priceRule.DiscountPercentage > 100)
        {
            throw new ArgumentException("Invalid discount percentage.");
        }

        return priceRule.BasePrice *
               (1 - priceRule.DiscountPercentage / 100m);
    }
    public async Task<int> GetAvailableSeatCountAsync(int flightId)
    {
        if (flightId <= 0)
        {
            throw new ArgumentException("Invalid flight ID.");
        }
        var flight = await _flightRepository.GetFirstOrDefaultAsync(f => f.Id == flightId, "Aircraft");

        if (flight == null)
        {
            throw new KeyNotFoundException($"Flight with ID {flightId} not found.");
        }
        var priceRules = await _flightPriceRuleRepository.FindAsync( x => x.FlightId == flightId);
        // Every non-cancelled ticket (pending or confirmed reservation) occupies a seat.
        var occupiedTickets = await _ticketRepository.FindAsync(x => x.FlightId == flightId && x.Status != TicketStatus.Cancelled);

        int available = 0;
        foreach (var classType in new[] { ClassType.Business, ClassType.Economy })
        {
            var rule = priceRules.FirstOrDefault(r => r.ClassType == classType);
            if (rule == null)
            {
                continue; // a class without a price rule cannot be sold
            }
            int capacity = GetClassCapacity(flight.Aircraft, classType, rule);
            available += Math.Max(0, capacity - occupiedTickets.Count(t => t.ClassType == classType));
        }
        return available;
    }
    public async Task<RevenueReportDto> GetFlightRevenueAsync(int flightId)
    {
        if (flightId <= 0)
        {
            throw new ArgumentException("Invalid flight ID.");
        }
        var flight = await _flightRepository.GetByIdAsync(flightId);
        if (flight == null)
        {
            throw new KeyNotFoundException($"Flight with ID {flightId} not found.");
        }
        var tickets = await _ticketRepository.FindAsync(SoldTicketFilter(flightId));

        return new RevenueReportDto
        {
            FlightId = flight.Id,
            FlightNumber = flight.FlightNumber,
            SoldTicketCount = tickets.Count,
            TotalRevenue = tickets.Sum(x => x.FinalPrice)
        };
    }
    public async Task<int> GetSoldTicketCountAsync(int flightId)
    {
        if (flightId <= 0)
        {
            throw new ArgumentException("Invalid flight ID.");
        }
        var flight = await _flightRepository.GetByIdAsync(flightId);
        if (flight == null)
        {
            throw new KeyNotFoundException( $"Flight with ID {flightId} not found.");
        }
        var tickets = await _ticketRepository.FindAsync(SoldTicketFilter(flightId));
        return tickets.Count;
    }
    public async Task<decimal> GetTotalRevenueAsync()
    {
        var tickets = await _ticketRepository.FindAsync(x =>
            x.Status != TicketStatus.Cancelled &&
            x.Reservation.Status == ReservationStatus.Confirmed);
        return tickets.Sum(x => x.FinalPrice);
    }

    // A ticket counts as sold (and as revenue) only if it is not cancelled
    // and its reservation is confirmed (pending, cancelled and expired reservations are excluded).
    private static Expression<Func<Ticket, bool>> SoldTicketFilter(int flightId)
    {
        return x => x.FlightId == flightId &&
                    x.Status != TicketStatus.Cancelled &&
                    x.Reservation.Status == ReservationStatus.Confirmed;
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
