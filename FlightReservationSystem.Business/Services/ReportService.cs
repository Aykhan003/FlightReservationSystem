
using FlightReservationSystem.Business.Dtos.ForAllDtos;
using FlightReservationSystem.Business.Interfaces;
using FlightReservationSystem.DataAccess.Interfaces;
using FlightReservationSystem.Entity;
using FlightReservationSystem.Entity.Enums;
using FlightReservationSystem.Entity.Models;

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
        var flight = await _flightRepository.GetByIdAsync(flightId);

        if (flight == null)
        {
            throw new KeyNotFoundException($"Flight with ID {flightId} not found.");
        }
        var priceRules = await _flightPriceRuleRepository.FindAsync( x => x.FlightId == flightId);
        var tickets = await _ticketRepository.FindAsync(x => x.Reservation.FlightId == flightId && x.Status != TicketStatus.Cancelled);
        var totalSeatLimit = priceRules.Sum(x => x.AvailableSeatLimit);
        var soldTicketCount = tickets.Count;

        return Math.Max(0, totalSeatLimit - soldTicketCount);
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
        var tickets = await _ticketRepository.FindAsync(x => x.Reservation.FlightId == flightId && x.Status != TicketStatus.Cancelled);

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
        var tickets = await _ticketRepository.FindAsync(x => x.Reservation.FlightId == flightId &&x.Status != TicketStatus.Cancelled);
        return tickets.Count;
    }
    public async Task<decimal> GetTotalRevenueAsync()
    {
        var tickets = await _ticketRepository.FindAsync( x => x.Status != TicketStatus.Cancelled);
        return tickets.Sum(x => x.FinalPrice);
    }
}
