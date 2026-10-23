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

        CreateMap<CreateAircraftDto, Aircraft>();
        CreateMap<UpdateAircraftDto, Aircraft>();
        CreateMap<AircraftResponseDto, Aircraft>().ReverseMap();

        CreateMap<UpdateFlightDto, Flight>();
        CreateMap<Flight, FlightResponseDto>().ReverseMap();
        CreateMap<CreateFlightDto, Flight>();
        CreateMap<AvailableFlightResponseDto, Flight>().ReverseMap();
        CreateMap<FlightSearchDto, Flight>().ReverseMap();

        CreateMap<CreateFlightPriceRuleDto, FlightPriceRule>();
        CreateMap<UpdateFlightPriceRuleDto, FlightPriceRule>();
        CreateMap<FlightPriceRule, FlightPriceRuleResponseDto>().ReverseMap();

        CreateMap<CreatePassengerDto, Passenger>();
        CreateMap<UpdatePassengerDto, Passenger>();
        CreateMap<Passenger, PassengerResponseDto>().ReverseMap();

        CreateMap<CreateReservationDto, Reservation>();
        CreateMap<ReservationResponseDto, Reservation>().ReverseMap();
        CreateMap<ReservationSummaryDto, Reservation>().ReverseMap();
        CreateMap<ReservationTicketRequestDto, Reservation>().ReverseMap();
        CreateMap<CancelReservationDto, Reservation>().ReverseMap();

        CreateMap<TicketResponseDto, Ticket>().ReverseMap();
        CreateMap<BookTicketDto, Ticket>().ReverseMap();
        CreateMap<CancelTicketDto, Ticket>().ReverseMap();
    }
}
