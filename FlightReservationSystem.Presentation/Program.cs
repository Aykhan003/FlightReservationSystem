using AutoMapper;
using FlightReservationSystem.Business.Mappers;
using FlightReservationSystem.Business.Dtos.AircraftDtos;
using FlightReservationSystem.Business.Dtos.AirportDtos;
using FlightReservationSystem.Business.Dtos.FlightDtos;
using FlightReservationSystem.Business.Dtos.FlightPriceRuleDtos;
using FlightReservationSystem.Business.Dtos.PassengerDtos;
using FlightReservationSystem.Business.Dtos.ReservationDtos;
using FlightReservationSystem.Business.Dtos.TicketDtos;
using FlightReservationSystem.Business.Interfaces;
using FlightReservationSystem.Business.Services;
using FlightReservationSystem.DataAccess.Configurations;
using FlightReservationSystem.DataAccess.Contexts;
using FlightReservationSystem.DataAccess.Interfaces;
using FlightReservationSystem.DataAccess.Repositories;
using FlightReservationSystem.Entity.Enums;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;

namespace FlightReservationSystem.Presentation;

public class Program
{
    private static IAircraftService _aircraftService = null!;
    private static IAirportService _airportService = null!;
    private static IFlightService _flightService = null!;
    private static IPassengerService _passengerService = null!;
    private static IReservationService _reservationService = null!;
    private static ITicketService _ticketService = null!;
    private static IFlightPriceRuleService _flightPriceRuleService = null!;
    private static IReportService _reportService = null!;

    private static ServiceProvider _rootProvider = null!;
    private static IServiceScope? _currentScope;

    public static async Task Main(string[] args)
    {
        var services = new ServiceCollection();

        services.AddDbContext<FlightReservationSystemDbContext>();

        services.AddScoped(
            typeof(IGenericRepository<>),
            typeof(GenericRepository<>));
        services.AddLogging();

        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<MapperProfile>();
        });
        services.AddScoped<IAircraftService, AircraftService>();
        services.AddScoped<IAirportService, AirportService>();
        services.AddScoped<IFlightService, FlightService>();
        services.AddScoped<IPassengerService, PassengerService>();
        services.AddScoped<IReservationService, ReservationService>();
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<IFlightPriceRuleService, FlightPriceRuleService>();
        services.AddScoped<IReportService, ReportService>();

        using var serviceProvider = services.BuildServiceProvider();
        _rootProvider = serviceProvider;

        bool running = true;

        while (running)
        {
            Console.Clear();
            PrintHeader("FLIGHT RESERVATION SYSTEM");
            await ExpireOverdueReservationsAsync();

            Console.WriteLine("1. Aircraft Management");
            Console.WriteLine("2. Airport Management");
            Console.WriteLine("3. Flight Management");
            Console.WriteLine("4. Passenger Management");
            Console.WriteLine("5. Reservation Management");
            Console.WriteLine("6. Ticket Management");
            Console.WriteLine("7. Flight Price Rule Management");
            Console.WriteLine("8. Reports");
            Console.WriteLine("0. Exit");

            Console.WriteLine("----------------------------------");
            string choice = ReadText("Choose an option: ");

            try
            {
                switch (choice)
                {
                    case "1":
                        await AircraftMenuAsync();
                        break;
                    case "2":
                        await AirportMenuAsync();
                        break;
                    case "3":
                        await FlightMenuAsync();
                        break;
                    case "4":
                        await PassengerMenuAsync();
                        break;
                    case "5":
                        await ReservationMenuAsync();
                        break;
                    case "6":
                        await TicketMenuAsync();
                        break;
                    case "7":
                        await FlightPriceRuleMenuAsync();
                        break;
                    case "8":
                        await ReportsMenuAsync();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("Application closed.");
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        Pause();
                        break;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        _currentScope?.Dispose();
    }

    // Pending reservations that were not confirmed in time (or whose flight has departed)
    // are marked as Expired automatically and their seats are released.
    private static async Task ExpireOverdueReservationsAsync()
    {
        try
        {
            BeginNewScope();
            int expired = await _reservationService.ExpireOverdueReservationsAsync();
            if (expired > 0)
            {
                Console.WriteLine($"{expired} overdue reservation(s) were marked as Expired.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Could not update expired reservations: {ex.Message}");
        }
    }

    // Creates a fresh DI scope (and therefore a fresh DbContext) for each operation,
    // so a failed SaveChanges or stale tracked data cannot affect the next operation.
    private static void BeginNewScope()
    {
        _currentScope?.Dispose();
        _currentScope = _rootProvider.CreateScope();

        var provider = _currentScope.ServiceProvider;

        _aircraftService = provider.GetRequiredService<IAircraftService>();
        _airportService = provider.GetRequiredService<IAirportService>();
        _flightService = provider.GetRequiredService<IFlightService>();
        _passengerService = provider.GetRequiredService<IPassengerService>();
        _reservationService = provider.GetRequiredService<IReservationService>();
        _ticketService = provider.GetRequiredService<ITicketService>();
        _flightPriceRuleService = provider.GetRequiredService<IFlightPriceRuleService>();
        _reportService = provider.GetRequiredService<IReportService>();
    }

    // =========================================================
    // AIRCRAFT MANAGEMENT
    // =========================================================

    private static async Task AircraftMenuAsync()
    {
        bool running = true;

        while (running)
        {
            BeginNewScope();
            Console.Clear();
            PrintHeader("AIRCRAFT MANAGEMENT");

            Console.WriteLine("1. Add Aircraft");
            Console.WriteLine("2. Update Aircraft");
            Console.WriteLine("3. Delete Aircraft");
            Console.WriteLine("4. List All Aircraft");
            Console.WriteLine("5. Search Aircraft by ID");
            Console.WriteLine("6. List Aircraft by Status");
            Console.WriteLine("7. List Flights of Aircraft");
            Console.WriteLine("0. Back");

            switch (ReadText("Choose an option: "))
            {
                case "1":
                    {
                        var dto = new CreateAircraftDto
                        {
                            Model = ReadText("Aircraft model: "),
                            RegistrationNumber = ReadText("Registration number: "),
                            Capacity = ReadInt("Total capacity: "),
                            BusinessClassSeats = ReadInt("Business class seats: "),
                            EconomyClassSeats = ReadInt("Economy class seats: ")
                        };

                        var result = await _aircraftService.CreateAircraftAsync(dto);
                        PrintObject(result);
                        break;
                    }

                case "2":
                    {
                        int id = ReadInt("Aircraft ID: ");

                        var dto = new UpdateAircraftDto
                        {
                            Model = ReadText("New model: "),
                            Capacity = ReadInt("New total capacity: "),
                            BusinessClassSeats = ReadInt("Business class seats: "),
                            EconomyClassSeats = ReadInt("Economy class seats: "),
                            Status = ReadEnum<AircraftStatus>("Aircraft status")
                        };

                        var result = await _aircraftService.UpdateAircraftAsync(id, dto);
                        PrintObject(result);
                        break;
                    }

                case "3":
                    {
                        int id = ReadInt("Aircraft ID to delete: ");
                        await _aircraftService.DeleteAircraftAsync(id);
                        Console.WriteLine("Aircraft deleted successfully.");
                        break;
                    }

                case "4":
                    {
                        var result = await _aircraftService.GetAllAircraftsAsync();
                        PrintList(result);
                        break;
                    }

                case "5":
                    {
                        int id = ReadInt("Aircraft ID: ");
                        var result = await _aircraftService.GetAircraftByIdAsync(id);
                        PrintObject(result);
                        break;
                    }

                case "6":
                    {
                        var status = ReadEnum<AircraftStatus>("Aircraft status");
                        var result = await _aircraftService.GetAircraftsByStatusAsync(status);
                        PrintList(result);
                        break;
                    }

                case "7":
                    {
                        int id = ReadInt("Aircraft ID: ");
                        var result = await _aircraftService.GetAircraftFlights(id);
                        PrintList(result);
                        break;
                    }

                case "0":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }

            if (running)
                Pause();
        }
    }

    // =========================================================
    // AIRPORT MANAGEMENT
    // =========================================================

    private static async Task AirportMenuAsync()
    {
        bool running = true;

        while (running)
        {
            BeginNewScope();
            Console.Clear();
            PrintHeader("AIRPORT MANAGEMENT");

            Console.WriteLine("1. Add Airport");
            Console.WriteLine("2. Update Airport");
            Console.WriteLine("3. Delete Airport");
            Console.WriteLine("4. List All Airports");
            Console.WriteLine("5. Search Airport by ID");
            Console.WriteLine("6. Search Airport by Code");
            Console.WriteLine("7. Search Airports by City");
            Console.WriteLine("8. Search Airports by Country");
            Console.WriteLine("9. Search Airport (name, code, city or country)");
            Console.WriteLine("0. Back");

            switch (ReadText("Choose an option: "))
            {
                case "1":
                    {
                        var dto = new CreateAirportDto
                        {
                            Name = ReadText("Airport name: "),
                            Code = ReadText("Airport code: ").ToUpper(),
                            City = ReadText("City: "),
                            Country = ReadText("Country: ")
                        };

                        var result = await _airportService.CreateAirportAsync(dto);
                        PrintObject(result);
                        break;
                    }

                case "2":
                    {
                        int id = ReadInt("Airport ID: ");

                        var dto = new UpdateAirportDto
                        {
                            Name = ReadText("New airport name: "),
                            City = ReadText("New city: "),
                            Country = ReadText("New country: ")
                        };

                        var result = await _airportService.UpdateAirportAsync(id, dto);
                        PrintObject(result);
                        break;
                    }

                case "3":
                    {
                        int id = ReadInt("Airport ID to delete: ");
                        await _airportService.DeleteAirportAsync(id);
                        Console.WriteLine("Airport deleted successfully.");
                        break;
                    }

                case "4":
                    {
                        var result = await _airportService.GetAllAirportsAsync();
                        PrintList(result);
                        break;
                    }

                case "5":
                    {
                        int id = ReadInt("Airport ID: ");
                        var result = await _airportService.GetAirportByIdAsync(id);
                        PrintObject(result);
                        break;
                    }

                case "6":
                    {
                        string code = ReadText("Airport code: ");
                        var result = await _airportService.GetAirportsByCodeAsync(code);
                        PrintObject(result);
                        break;
                    }

                case "7":
                    {
                        string city = ReadText("City: ");
                        var result = await _airportService.GetAirportsByCityAsync(city);
                        PrintList(result);
                        break;
                    }

                case "8":
                    {
                        string country = ReadText("Country: ");
                        var result = await _airportService.GetAirportsByCountryAsync(country);
                        PrintList(result);
                        break;
                    }

                case "9":
                    {
                        string term = ReadText("Search text: ");
                        var result = await _airportService.SearchAirportsAsync(term);
                        PrintObject(result);
                        break;
                    }

                case "0":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }

            if (running)
                Pause();
        }
    }

    // =========================================================
    // FLIGHT MANAGEMENT
    // =========================================================

    private static async Task FlightMenuAsync()
    {
        bool running = true;

        while (running)
        {
            BeginNewScope();
            Console.Clear();
            PrintHeader("FLIGHT MANAGEMENT");

            Console.WriteLine("1. Add Flight");
            Console.WriteLine("2. Update Flight");
            Console.WriteLine("3. Delete Flight");
            Console.WriteLine("4. List All Flights");
            Console.WriteLine("5. Search Flight by ID");
            Console.WriteLine("6. Search Flight by Flight Number");
            Console.WriteLine("7. Cancel Flight");
            Console.WriteLine("8. List Flights by Status");
            Console.WriteLine("9. Search Available Flights by Date Range");
            Console.WriteLine("10. Search Flights by Route and Date");
            Console.WriteLine("11. Check Flight Seats");
            Console.WriteLine("12. List Flights by Date Interval");
            Console.WriteLine("13. List Flights (Paged)");
            Console.WriteLine("0. Back");

            switch (ReadText("Choose an option: "))
            {
                case "1":
                    {
                        var dto = new CreateFlightDto
                        {
                            FlightNumber = ReadText("Flight number: "),
                            AircraftId = ReadInt("Aircraft ID: "),
                            DepartureAirportId = ReadInt("Departure airport ID: "),
                            ArrivalAirportId = ReadInt("Arrival airport ID: "),
                            DepartureTime = ReadDateTime("Departure date and time"),
                            ArrivalTime = ReadDateTime("Arrival date and time")
                        };

                        var result = await _flightService.CreateFlightAsync(dto);
                        PrintObject(result);
                        break;
                    }

                case "2":
                    {
                        int id = ReadInt("Flight ID: ");

                        var dto = new UpdateFlightDto
                        {
                            AircraftId = ReadInt("Aircraft ID: "),
                            DepartureAirportId = ReadInt("Departure airport ID: "),
                            ArrivalAirportId = ReadInt("Arrival airport ID: "),
                            DepartureTime = ReadDateTime("Departure date and time"),
                            ArrivalTime = ReadDateTime("Arrival date and time")
                        };

                        var result = await _flightService.UpdateFlightAsync(id, dto);
                        PrintObject(result);
                        break;
                    }

                case "3":
                    {
                        int id = ReadInt("Flight ID to delete: ");
                        await _flightService.DeleteFlightAsync(id);
                        Console.WriteLine("Flight deleted successfully.");
                        break;
                    }

                case "4":
                    {
                        var result = await _flightService.GetAllFlightsAsync();
                        PrintList(result);
                        break;
                    }

                case "5":
                    {
                        int id = ReadInt("Flight ID: ");
                        var result = await _flightService.GetFlightByIdAsync(id);
                        PrintObject(result);
                        break;
                    }

                case "6":
                    {
                        string number = ReadText("Flight number: ");
                        var result = await _flightService.GetFlightByFlightNumberAsync(number);
                        PrintObject(result);
                        break;
                    }

                case "7":
                    {
                        int id = ReadInt("Flight ID to cancel: ");
                        var result = await _flightService.CancelFlightAsync(id);
                        PrintObject(result);
                        break;
                    }

                case "8":
                    {
                        var status = ReadEnum<FlightStatus>("Flight status");
                        var result = await _flightService.GetFlightsByStatus(status);
                        PrintList(result);
                        break;
                    }

                case "9":
                    {
                        DateTime start = ReadDateTime("Start date and time");
                        DateTime end = ReadDateTime("End date and time");
                        var result = await _flightService.GetAvailableFlightsAsync(start, end);
                        PrintList(result);
                        break;
                    }

                case "10":
                    {
                        var dto = new FlightSearchDto
                        {
                            DepartureAirportCode = ReadText("Departure airport code: ").ToUpper(),
                            ArrivalAirportCode = ReadText("Arrival airport code: ").ToUpper(),
                            DepartureDate = ReadDateTime("Departure date"),
                            MinPrice = ReadOptionalDecimal("Minimum price (Enter to skip): "),
                            MaxPrice = ReadOptionalDecimal("Maximum price (Enter to skip): "),
                            ClassType = ReadEnum<ClassType>("Ticket class")
                        };

                        var result = await _flightService.SearchFlights(dto);
                        PrintList(result);
                        break;
                    }

                case "11":
                    {
                        int id = ReadInt("Flight ID: ");
                        var result = await _flightService.GetAvailableSeatsAsync(id);
                        PrintList(result);
                        break;
                    }

                case "12":
                    {
                        DateTime start = ReadDateTime("Start date and time");
                        DateTime end = ReadDateTime("End date and time");
                        var result = await _flightService.GetFlightsByDateIntervalAsync(start, end);
                        PrintList(result);
                        break;
                    }

                case "13":
                    {
                        int pageNumber = ReadInt("Page number: ");
                        int pageSize = ReadInt("Page size: ");
                        var page = await _flightService.GetFlightsPagedAsync(pageNumber, pageSize);
                        PrintList(page.Items);
                        Console.WriteLine($"Page {page.PageNumber} of {page.TotalPages} (total flights: {page.TotalCount})");
                        break;
                    }

                case "0":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }

            if (running)
                Pause();
        }
    }

    // =========================================================
    // PASSENGER MANAGEMENT
    // =========================================================

    private static async Task PassengerMenuAsync()
    {
        bool running = true;

        while (running)
        {
            BeginNewScope();
            Console.Clear();
            PrintHeader("PASSENGER MANAGEMENT");

            Console.WriteLine("1. Add Passenger");
            Console.WriteLine("2. Update Passenger");
            Console.WriteLine("3. Delete Passenger");
            Console.WriteLine("4. List All Passengers");
            Console.WriteLine("5. Search Passenger by ID");
            Console.WriteLine("6. Search Passenger by Passport Number");
            Console.WriteLine("7. Search Passengers");
            Console.WriteLine("8. List Passenger Reservations");
            Console.WriteLine("9. List Passenger Tickets");
            Console.WriteLine("0. Back");

            switch (ReadText("Choose an option: "))
            {
                case "1":
                    {
                        var dto = new CreatePassengerDto
                        {
                            FullName = ReadText("Full name: "),
                            PassportNumber = ReadText("Passport number: "),
                            Email = ReadText("Email: "),
                            PhoneNumber = ReadText("Phone number: "),
                            DateOfBirth = ReadDateTime("Date of birth")
                        };

                        var result = await _passengerService.CreatePassengerAsync(dto);
                        PrintObject(result);
                        break;
                    }

                case "2":
                    {
                        int id = ReadInt("Passenger ID: ");

                        var dto = new UpdatePassengerDto
                        {
                            FullName = ReadText("Full name: "),
                            Email = ReadText("Email: "),
                            PhoneNumber = ReadText("Phone number: "),
                            DateOfBirth = ReadDateTime("Date of birth")
                        };

                        var result = await _passengerService.UpdatePassengerAsync(id, dto);
                        PrintObject(result);
                        break;
                    }

                case "3":
                    {
                        int id = ReadInt("Passenger ID to delete: ");
                        await _passengerService.DeletePassengerAsync(id);
                        Console.WriteLine("Passenger deleted successfully.");
                        break;
                    }

                case "4":
                    {
                        var result = await _passengerService.GetAllPassengersAsync();
                        PrintList(result);
                        break;
                    }

                case "5":
                    {
                        int id = ReadInt("Passenger ID: ");
                        var result = await _passengerService.GetPassengerByIdAsync(id);
                        PrintObject(result);
                        break;
                    }

                case "6":
                    {
                        string passport = ReadText("Passport number: ");
                        var result = await _passengerService.GetPassengerByPassportNumberAsync(passport);
                        PrintObject(result);
                        break;
                    }

                case "7":
                    {
                        string search = ReadText("Name, passport number or email: ");
                        var result = await _passengerService.SearchPassengersAsync(search);
                        PrintList(result);
                        break;
                    }

                case "8":
                    {
                        int id = ReadInt("Passenger ID: ");
                        var result = await _passengerService.GetPassengerReservationsAsync(id);
                        PrintList(result);
                        break;
                    }

                case "9":
                    {
                        int id = ReadInt("Passenger ID: ");
                        var result = await _passengerService.GetPassengerTicketsAsync(id);
                        PrintList(result);
                        break;
                    }

                case "0":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }

            if (running)
                Pause();
        }
    }

    // =========================================================
    // RESERVATION MANAGEMENT
    // =========================================================

    private static async Task ReservationMenuAsync()
    {
        bool running = true;

        while (running)
        {
            BeginNewScope();
            Console.Clear();
            PrintHeader("RESERVATION MANAGEMENT");

            Console.WriteLine("1. Create Reservation");
            Console.WriteLine("2. Update Reservation");
            Console.WriteLine("3. Delete Reservation");
            Console.WriteLine("4. List All Reservations");
            Console.WriteLine("5. Search Reservation by ID");
            Console.WriteLine("6. Search Reservation by Code");
            Console.WriteLine("7. Confirm Reservation");
            Console.WriteLine("8. Cancel Reservation");
            Console.WriteLine("9. List Reservations by Passenger ID");
            Console.WriteLine("10. List Reservations by Flight ID");
            Console.WriteLine("11. List Reservations by Status");
            Console.WriteLine("12. Expire Reservation");
            Console.WriteLine("13. List Reservations by Date Interval");
            Console.WriteLine("0. Back");

            switch (ReadText("Choose an option: "))
            {
                case "1":
                    {
                        var dto = ReadReservationDto();
                        var result = await _reservationService.CreateReservationAsync(dto);
                        PrintObject(result);
                        break;
                    }

                case "2":
                    {
                        int id = ReadInt("Reservation ID: ");
                        var dto = ReadReservationDto();
                        var result = await _reservationService.UpdateReservationAsync(id, dto);
                        PrintObject(result);
                        break;
                    }

                case "3":
                    {
                        int id = ReadInt("Reservation ID to delete: ");
                        await _reservationService.DeleteReservationAsync(id);
                        Console.WriteLine("Reservation deleted successfully.");
                        break;
                    }

                case "4":
                    {
                        var result = await _reservationService.GetAllReservationsAsync();
                        PrintList(result);
                        break;
                    }

                case "5":
                    {
                        int id = ReadInt("Reservation ID: ");
                        var result = await _reservationService.GetReservationByIdAsync(id);
                        PrintObject(result);
                        break;
                    }

                case "6":
                    {
                        string code = ReadText("Reservation code: ");
                        var result = await _reservationService.GetReservationByCodeAsync(code);
                        PrintObject(result);
                        break;
                    }

                case "7":
                    {
                        int id = ReadInt("Reservation ID to confirm: ");
                        var result = await _reservationService.ConfirmReservationAsync(id);
                        PrintObject(result);
                        break;
                    }

                case "8":
                    {
                        int id = ReadInt("Reservation ID to cancel: ");

                        var dto = new CancelReservationDto
                        {
                            Reason = ReadText("Cancellation reason: ")
                        };

                        var result = await _reservationService.CancelReservationAsync(id, dto);
                        PrintObject(result);
                        break;
                    }

                case "9":
                    {
                        int id = ReadInt("Passenger ID: ");
                        var result = await _reservationService.GetReservationsByPassengerIdAsync(id);
                        PrintList(result);
                        break;
                    }

                case "10":
                    {
                        int id = ReadInt("Flight ID: ");
                        var result = await _reservationService.GetReservationsByFlightIdAsync(id);
                        PrintList(result);
                        break;
                    }

                case "11":
                    {
                        var status = ReadEnum<ReservationStatus>("Reservation status");
                        var result = await _reservationService.GetReservationsByStatusAsync(status);
                        PrintList(result);
                        break;
                    }

                case "12":
                    {
                        int id = ReadInt("Reservation ID to expire: ");
                        var result = await _reservationService.ExpireReservationAsync(id);
                        PrintObject(result);
                        break;
                    }

                case "13":
                    {
                        DateTime start = ReadDateTime("Start date and time");
                        DateTime end = ReadDateTime("End date and time");
                        var result = await _reservationService.GetReservationsByDateIntervalAsync(start, end);
                        PrintList(result);
                        break;
                    }

                case "0":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }

            if (running)
                Pause();
        }
    }

    private static CreateReservationDto ReadReservationDto()
    {
        int passengerId = ReadInt("Passenger ID: ");
        int flightId = ReadInt("Flight ID: ");
        int ticketCount = ReadInt("Number of tickets: ");

        var tickets = new List<ReservationTicketRequestDto>();

        for (int i = 0; i < ticketCount; i++)
        {
            Console.WriteLine($"\nTicket {i + 1}");

            tickets.Add(new ReservationTicketRequestDto
            {
                SeatNumber = ReadText("Seat number (e.g. 1A): "),
                ClassType = ReadEnum<ClassType>("Ticket class")
            });
        }

        return new CreateReservationDto
        {
            PassengerId = passengerId,
            FlightId = flightId,
            Tickets = tickets
        };
    }

    // =========================================================
    // TICKET MANAGEMENT
    // =========================================================

    private static async Task TicketMenuAsync()
    {
        bool running = true;

        while (running)
        {
            BeginNewScope();
            Console.Clear();
            PrintHeader("TICKET MANAGEMENT");

            Console.WriteLine("1. Book Ticket");
            Console.WriteLine("2. Cancel Ticket");
            Console.WriteLine("3. List All Tickets");
            Console.WriteLine("4. Search Ticket by ID");
            Console.WriteLine("5. List Tickets by Reservation ID");
            Console.WriteLine("6. List Tickets by Flight ID");
            Console.WriteLine("7. List Tickets by Status");
            Console.WriteLine("8. Validate Seat Availability");
            Console.WriteLine("0. Back");

            switch (ReadText("Choose an option: "))
            {
                case "1":
                    {
                        var dto = new BookTicketDto
                        {
                            ReservationId = ReadInt("Reservation ID: "),
                            SeatNumber = ReadText("Seat number: "),
                            ClassType = ReadEnum<ClassType>("Ticket class")
                        };

                        var result = await _ticketService.BookTicketAsync(dto);
                        PrintObject(result);
                        break;
                    }

                case "2":
                    {
                        int id = ReadInt("Ticket ID to cancel: ");

                        var dto = new CancelTicketDto
                        {
                            Reason = ReadText("Cancellation reason: ")
                        };

                        var result = await _ticketService.CancelTicketAsync(id, dto);
                        PrintObject(result);
                        break;
                    }

                case "3":
                    {
                        var result = await _ticketService.GetAllTicketsAsync();
                        PrintList(result);
                        break;
                    }

                case "4":
                    {
                        int id = ReadInt("Ticket ID: ");
                        var result = await _ticketService.GetTicketByIdAsync(id);
                        PrintObject(result);
                        break;
                    }

                case "5":
                    {
                        int id = ReadInt("Reservation ID: ");
                        var result = await _ticketService.GetTicketsByReservationId(id);
                        PrintList(result);
                        break;
                    }

                case "6":
                    {
                        int id = ReadInt("Flight ID: ");
                        var result = await _ticketService.GetTicketsByFlightId(id);
                        PrintList(result);
                        break;
                    }

                case "7":
                    {
                        var status = ReadEnum<TicketStatus>("Ticket status");
                        var result = await _ticketService.GetTicketsByStatus(status);
                        PrintList(result);
                        break;
                    }

                case "8":
                    {
                        int reservationId = ReadInt("Reservation ID: ");
                        string seatNumber = ReadText("Seat number: ");

                        bool available = await _ticketService.ValidateSeatAvailabilityAsync(
                            reservationId,
                            seatNumber);

                        Console.WriteLine(available
                            ? "The seat is available."
                            : "The seat is not available.");

                        break;
                    }

                case "0":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }

            if (running)
                Pause();
        }
    }

    // =========================================================
    // FLIGHT PRICE RULE MANAGEMENT
    // =========================================================

    private static async Task FlightPriceRuleMenuAsync()
    {
        bool running = true;

        while (running)
        {
            BeginNewScope();
            Console.Clear();
            PrintHeader("FLIGHT PRICE RULE MANAGEMENT");

            Console.WriteLine("1. Add Price Rule");
            Console.WriteLine("2. Update Price Rule");
            Console.WriteLine("3. Delete Price Rule");
            Console.WriteLine("4. List All Price Rules");
            Console.WriteLine("5. Search Price Rule by ID");
            Console.WriteLine("6. List Price Rules by Flight ID");
            Console.WriteLine("0. Back");

            switch (ReadText("Choose an option: "))
            {
                case "1":
                    {
                        var dto = new CreateFlightPriceRuleDto
                        {
                            FlightId = ReadInt("Flight ID: "),
                            ClassType = ReadEnum<ClassType>("Ticket class"),
                            BasePrice = ReadDecimal("Base price: "),
                            AvailableSeatLimit = ReadInt("Available seat limit: "),
                            DiscountPercentage = ReadDecimal("Discount percentage: ")
                        };

                        var result = await _flightPriceRuleService.AddFlightPriceRuleAsync(dto);
                        PrintObject(result);
                        break;
                    }

                case "2":
                    {
                        int id = ReadInt("Price rule ID: ");

                        var dto = new UpdateFlightPriceRuleDto
                        {
                            BasePrice = ReadDecimal("New base price: "),
                            AvailableSeatLimit = ReadInt("Available seat limit: "),
                            DiscountPercentage = ReadDecimal("Discount percentage: ")
                        };

                        var result = await _flightPriceRuleService.UpdateFlightPriceRuleAsync(id, dto);
                        PrintObject(result);
                        break;
                    }

                case "3":
                    {
                        int id = ReadInt("Price rule ID to delete: ");
                        await _flightPriceRuleService.RemoveFlightPriceRuleAsync(id);
                        Console.WriteLine("Price rule deleted successfully.");
                        break;
                    }

                case "4":
                    {
                        var result = await _flightPriceRuleService.GetAllFlightPriceRulesAsync();
                        PrintList(result);
                        break;
                    }

                case "5":
                    {
                        int id = ReadInt("Price rule ID: ");
                        var result = await _flightPriceRuleService.GetFlightPriceRuleByIdAsync(id);
                        PrintObject(result);
                        break;
                    }

                case "6":
                    {
                        int id = ReadInt("Flight ID: ");
                        var result = await _flightPriceRuleService.GetFlightPriceRulesByFlightIdAsync(id);
                        PrintList(result);
                        break;
                    }

                case "0":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }

            if (running)
                Pause();
        }
    }

    // =========================================================
    // REPORTS
    // =========================================================

    private static async Task ReportsMenuAsync()
    {
        bool running = true;

        while (running)
        {
            BeginNewScope();
            Console.Clear();
            PrintHeader("REPORTS");

            Console.WriteLine("1. List All Flights");
            Console.WriteLine("2. List All Reservations");
            Console.WriteLine("3. List All Tickets");
            Console.WriteLine("4. Flight Revenue Report");
            Console.WriteLine("5. Total Revenue");
            Console.WriteLine("6. Sold Ticket Count by Flight");
            Console.WriteLine("7. Available Seat Count by Flight");
            Console.WriteLine("8. Calculate Ticket Price");
            Console.WriteLine("9. Calculate Ticket Price with Discount");
            Console.WriteLine("0. Back");

            switch (ReadText("Choose an option: "))
            {
                case "1":
                    {
                        var result = await _flightService.GetAllFlightsAsync();
                        PrintList(result);
                        break;
                    }

                case "2":
                    {
                        var result = await _reservationService.GetAllReservationsAsync();
                        PrintList(result);
                        break;
                    }

                case "3":
                    {
                        var result = await _ticketService.GetAllTicketsAsync();
                        PrintList(result);
                        break;
                    }

                case "4":
                    {
                        int flightId = ReadInt("Flight ID: ");
                        var result = await _reportService.GetFlightRevenueAsync(flightId);
                        PrintObject(result);
                        break;
                    }

                case "5":
                    {
                        var result = await _reportService.GetTotalRevenueAsync();
                        Console.WriteLine($"Total revenue: {result}");
                        break;
                    }

                case "6":
                    {
                        int flightId = ReadInt("Flight ID: ");
                        var result = await _reportService.GetSoldTicketCountAsync(flightId);
                        Console.WriteLine($"Sold tickets: {result}");
                        break;
                    }

                case "7":
                    {
                        int flightId = ReadInt("Flight ID: ");
                        var result = await _reportService.GetAvailableSeatCountAsync(flightId);
                        Console.WriteLine($"Available seats: {result}");
                        break;
                    }

                case "8":
                    {
                        int flightId = ReadInt("Flight ID: ");
                        var classType = ReadEnum<ClassType>("Ticket class");

                        var result = await _reportService.CalculateTicketPriceAsync(
                            flightId,
                            classType);

                        Console.WriteLine($"Base ticket price: {result}");
                        break;
                    }

                case "9":
                    {
                        int flightId = ReadInt("Flight ID: ");
                        var classType = ReadEnum<ClassType>("Ticket class");
                        var result = await _reportService.ApplyDiscountAsync(
                            flightId,
                            classType);

                        Console.WriteLine($"Price after discount: {result}");
                        break;
                    }

                case "0":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }

            if (running)
                Pause();
        }
    }

    // =========================================================
    // HELPER METHODS
    // =========================================================

    private static void PrintHeader(string title)
    {
        Console.WriteLine("==========================================");
        Console.WriteLine($"       {title}");
        Console.WriteLine("==========================================");
    }

    private static string ReadText(string message)
    {
        Console.Write(message);
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    private static int ReadInt(string message)
    {
        while (true)
        {
            string input = ReadText(message);

            if (int.TryParse(input, out int value))
                return value;

            Console.WriteLine("Please enter a valid integer.");
        }
    }

    private static decimal ReadDecimal(string message)
    {
        while (true)
        {
            string input = ReadText(message);

            if (decimal.TryParse(input, out decimal value))
                return value;

            Console.WriteLine("Please enter a valid number.");
        }
    }

    private static decimal? ReadOptionalDecimal(string message)
    {
        while (true)
        {
            string input = ReadText(message);

            if (string.IsNullOrWhiteSpace(input))
                return null;

            if (decimal.TryParse(input, out decimal value))
                return value;

            Console.WriteLine("Please enter a valid number or press Enter to skip.");
        }
    }

    private static DateTime ReadDateTime(string description)
    {
        while (true)
        {
            string input = ReadText(
                $"{description} (e.g. 2026-12-25 14:30): ");

            if (DateTime.TryParse(input, out DateTime value))
                return value;

            Console.WriteLine("Invalid date/time. Please try again.");
        }
    }

    private static T ReadEnum<T>(string description)
        where T : struct, Enum
    {
        while (true)
        {
            Console.WriteLine($"{description} options:");

            foreach (var value in Enum.GetValues<T>())
                Console.WriteLine($"- {value}");

            string input = ReadText("Enter value: ");

            if (Enum.TryParse(input, true, out T result) &&
                Enum.IsDefined(typeof(T), result))
            {
                return result;
            }

            Console.WriteLine("Invalid option. Please choose one of the listed values.");
        }
    }

    private static void PrintObject<T>(T item)
    {
        Console.WriteLine();
        Console.WriteLine(JsonSerializer.Serialize(
            item,
            new JsonSerializerOptions
            {
                WriteIndented = true
            }));
    }

    private static void PrintList<T>(IEnumerable<T> items)
    {
        Console.WriteLine();

        var list = items.ToList();

        if (list.Count == 0)
        {
            Console.WriteLine("No records found.");
            return;
        }

        foreach (var item in list)
        {
            Console.WriteLine("------------------------------------------");

            Console.WriteLine(JsonSerializer.Serialize(
                item,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }));
        }

        Console.WriteLine("------------------------------------------");
        Console.WriteLine($"Total records: {list.Count}");
    }

    private static void ShowError(Exception ex)
    {
        Console.WriteLine();
        Console.WriteLine("Operation failed.");
        Console.WriteLine($"Reason: {ex.Message}");

        var inner = ex.InnerException;
        while (inner != null)
        {
            Console.WriteLine($"Details: {inner.Message}");
            inner = inner.InnerException;
        }
        Pause();
    }

    private static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}