using AutoMapper;
using FlightReservationSystem.Business.Dtos.AircraftDtos;
using FlightReservationSystem.Business.Dtos.AirportDtos;
using FlightReservationSystem.Business.Dtos.FlightDtos;
using FlightReservationSystem.Business.Dtos.FlightPriceRuleDtos;
using FlightReservationSystem.Business.Dtos.PassengerDtos;
using FlightReservationSystem.Business.Dtos.ReservationDtos;
using FlightReservationSystem.Business.Dtos.TicketDtos;
using FlightReservationSystem.Entity;
using FlightReservationSystem.Entity.Models;

namespace FlightReservationSystem.Business.Mappers;

public class MapperProfile : Profile
{
    public MapperProfile()
    {
        CreateMap<CreateAirportDto, Airport>();
        CreateMap<UpdateAirportDto, Airport>();
        CreateMap<Airport, AirportResponseDto>().ReverseMap();

        CreateMap<Aircraft, AircraftResponseDto>();

        CreateMap<CreateAircraftDto, Aircraft>();

        CreateMap<UpdateAircraftDto, Aircraft>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.RegistrationNumber, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedDate, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedDate, opt => opt.Ignore());

        CreateMap<UpdateFlightDto, Flight>();
        CreateMap<Flight, FlightResponseDto>()
            .ForMember(x => x.AircraftModel, o => o.MapFrom(s => s.Aircraft.Model))
            .ForMember(x => x.DepartureAirport, o => o.MapFrom(s => s.DepartureAirport.Name))
            .ForMember(x => x.ArrivalAirport, o => o.MapFrom(s => s.ArrivalAirport.Name));
        CreateMap<CreateFlightDto, Flight>();
        CreateMap<Flight, AvailableFlightResponseDto>()
            .ForMember(x => x.FlightId, o => o.MapFrom(s => s.Id))
            .ForMember(x => x.DepartureAirport, o => o.MapFrom(s => s.DepartureAirport.Name))
            .ForMember(x => x.ArrivalAirport, o => o.MapFrom(s => s.ArrivalAirport.Name))
            .ForMember(x => x.AvailableBusinessClassSeats, o => o.Ignore())
            .ForMember(x => x.AvailableEconomyClassSeats, o => o.Ignore())
            .ForMember(x => x.MinimumPrice, o => o.Ignore());
        CreateMap<FlightSearchDto, Flight>().ReverseMap();

        CreateMap<CreateFlightPriceRuleDto, FlightPriceRule>();
        CreateMap<UpdateFlightPriceRuleDto, FlightPriceRule>();
        CreateMap<FlightPriceRule, FlightPriceRuleResponseDto>().ReverseMap();

        CreateMap<CreatePassengerDto, Passenger>();
        CreateMap<UpdatePassengerDto, Passenger>();
        CreateMap<Passenger, PassengerResponseDto>().ReverseMap();

        // Tickets are created manually in ReservationService (with prices and seat checks),
        // so AutoMapper must not copy them from the request.
        CreateMap<CreateReservationDto, Reservation>()
            .ForMember(x => x.Tickets, o => o.Ignore());
        CreateMap<Reservation, ReservationResponseDto>()
            .ForMember(x => x.PassengerName, o => o.MapFrom(s => s.Passenger.FullName))
            .ForMember(x => x.FlightNumber, o => o.MapFrom(s => s.Flight.FlightNumber));
        CreateMap<Reservation, ReservationSummaryDto>()
            .ForMember(x => x.PassengerName, o => o.MapFrom(s => s.Passenger.FullName))
            .ForMember(x => x.FlightNumber, o => o.MapFrom(s => s.Flight.FlightNumber));
        CreateMap<ReservationTicketRequestDto, Ticket>();
        CreateMap<CancelReservationDto, Reservation>().ReverseMap();

        CreateMap<TicketResponseDto, Ticket>();
        CreateMap<Ticket, TicketResponseDto>()
            .ForMember(x => x.FlightNumber, o => o.MapFrom(s => s.Reservation.Flight.FlightNumber));
        CreateMap<BookTicketDto, Ticket>().ReverseMap();
        CreateMap<CancelTicketDto, Ticket>().ReverseMap();
    }
}
