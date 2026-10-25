using FlightReservationSystem.Business.Dtos.ForAllDtos;
using FlightReservationSystem.Entity.Enums;

namespace FlightReservationSystem.Business.Interfaces;

public interface IReportService
{
    Task<decimal> CalculateTicketPriceAsync( int flightId, ClassType classType);
    Task<decimal> ApplyDiscountAsync( int flightId, ClassType classType);
    Task<RevenueReportDto> GetFlightRevenueAsync(int flightId);
    Task<decimal> GetTotalRevenueAsync();
    Task<int> GetAvailableSeatCountAsync(int flightId);
    Task<int> GetSoldTicketCountAsync(int flightId);
}
