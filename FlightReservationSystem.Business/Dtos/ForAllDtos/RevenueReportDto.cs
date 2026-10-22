namespace FlightReservationSystem.Business.Dtos.ForAllDtos;

public class RevenueReportDto
{
    public int FlightId { get; set; }
    public string FlightNumber { get; set; } = null!;
    public int SoldTicketCount { get; set; }
    public decimal TotalRevenue { get; set; }
}
