namespace FlightReservationSystem.Business.Dtos.ReservationDtos;

public class CreateReservationDto
{
    public int PassengerId { get; set; }
    public int FlightId { get; set; }
    public List<ReservationTicketRequestDto> Tickets { get; set; } = new List<ReservationTicketRequestDto>();
}
