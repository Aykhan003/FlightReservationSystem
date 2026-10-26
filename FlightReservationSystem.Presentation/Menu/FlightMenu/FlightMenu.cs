using static FlightReservationSystem.Presentation.Menu.ConsoleHelper;

namespace FlightReservationSystem.Presentation.Menu;

// Flight Management (uçuşlar)
public class FlightMenu
{
    private readonly IServiceProvider _serviceProvider;

    public FlightMenu(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task ShowAsync()
    {
        bool running = true;

        while (running)
        {
            // Each operation gets its own scope (and its own DbContext).
            using var scope = _serviceProvider.CreateScope();
            var flightService = scope.ServiceProvider.GetRequiredService<IFlightService>();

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

                        var result = await flightService.CreateFlightAsync(dto);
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

                        var result = await flightService.UpdateFlightAsync(id, dto);
                        PrintObject(result);
                        break;
                    }

                case "3":
                    {
                        int id = ReadInt("Flight ID to delete: ");
                        await flightService.DeleteFlightAsync(id);
                        Console.WriteLine("Flight deleted successfully.");
                        break;
                    }

                case "4":
                    {
                        var result = await flightService.GetAllFlightsAsync();
                        PrintList(result);
                        break;
                    }

                case "5":
                    {
                        int id = ReadInt("Flight ID: ");
                        var result = await flightService.GetFlightByIdAsync(id);
                        PrintObject(result);
                        break;
                    }

                case "6":
                    {
                        string number = ReadText("Flight number: ");
                        var result = await flightService.GetFlightByFlightNumberAsync(number);
                        PrintObject(result);
                        break;
                    }

                case "7":
                    {
                        int id = ReadInt("Flight ID to cancel: ");
                        var result = await flightService.CancelFlightAsync(id);
                        PrintObject(result);
                        break;
                    }

                case "8":
                    {
                        var status = ReadEnum<FlightStatus>("Flight status");
                        var result = await flightService.GetFlightsByStatus(status);
                        PrintList(result);
                        break;
                    }

                case "9":
                    {
                        DateTime start = ReadDateTime("Start date and time");
                        DateTime end = ReadDateTime("End date and time");
                        var result = await flightService.GetAvailableFlightsAsync(start, end);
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

                        var result = await flightService.SearchFlights(dto);
                        PrintList(result);
                        break;
                    }

                case "11":
                    {
                        int id = ReadInt("Flight ID: ");
                        var result = await flightService.GetAvailableSeatsAsync(id);
                        PrintList(result);
                        break;
                    }

                case "12":
                    {
                        DateTime start = ReadDateTime("Start date and time");
                        DateTime end = ReadDateTime("End date and time");
                        var result = await flightService.GetFlightsByDateIntervalAsync(start, end);
                        PrintList(result);
                        break;
                    }

                case "13":
                    {
                        int pageNumber = ReadInt("Page number: ");
                        int pageSize = ReadInt("Page size: ");
                        var page = await flightService.GetFlightsPagedAsync(pageNumber, pageSize);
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
}
