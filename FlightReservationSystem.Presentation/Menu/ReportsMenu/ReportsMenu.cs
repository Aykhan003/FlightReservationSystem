using static FlightReservationSystem.Presentation.Menu.ConsoleHelper;

namespace FlightReservationSystem.Presentation.Menu;

// Reports (hesabatlar)
public class ReportsMenu
{
    private readonly IServiceProvider _serviceProvider;

    public ReportsMenu(IServiceProvider serviceProvider)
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
            var reportService = scope.ServiceProvider.GetRequiredService<IReportService>();
            var reservationService = scope.ServiceProvider.GetRequiredService<IReservationService>();
            var ticketService = scope.ServiceProvider.GetRequiredService<ITicketService>();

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
                        var result = await flightService.GetAllFlightsAsync();
                        PrintList(result);
                        break;
                    }

                case "2":
                    {
                        var result = await reservationService.GetAllReservationsAsync();
                        PrintList(result);
                        break;
                    }

                case "3":
                    {
                        var result = await ticketService.GetAllTicketsAsync();
                        PrintList(result);
                        break;
                    }

                case "4":
                    {
                        int flightId = ReadInt("Flight ID: ");
                        var result = await reportService.GetFlightRevenueAsync(flightId);
                        PrintObject(result);
                        break;
                    }

                case "5":
                    {
                        var result = await reportService.GetTotalRevenueAsync();
                        Console.WriteLine($"Total revenue: {result}");
                        break;
                    }

                case "6":
                    {
                        int flightId = ReadInt("Flight ID: ");
                        var result = await reportService.GetSoldTicketCountAsync(flightId);
                        Console.WriteLine($"Sold tickets: {result}");
                        break;
                    }

                case "7":
                    {
                        int flightId = ReadInt("Flight ID: ");
                        var result = await reportService.GetAvailableSeatCountAsync(flightId);
                        Console.WriteLine($"Available seats: {result}");
                        break;
                    }

                case "8":
                    {
                        int flightId = ReadInt("Flight ID: ");
                        var classType = ReadEnum<ClassType>("Ticket class");

                        var result = await reportService.CalculateTicketPriceAsync(
                            flightId,
                            classType);

                        Console.WriteLine($"Base ticket price: {result}");
                        break;
                    }

                case "9":
                    {
                        int flightId = ReadInt("Flight ID: ");
                        var classType = ReadEnum<ClassType>("Ticket class");
                        var result = await reportService.ApplyDiscountAsync(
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
}
