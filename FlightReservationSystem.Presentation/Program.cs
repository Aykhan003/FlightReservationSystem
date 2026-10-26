using FlightReservationSystem.Presentation.Menu;
using static FlightReservationSystem.Presentation.Menu.ConsoleHelper;

namespace FlightReservationSystem.Presentation;

public class Program
{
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

        bool running = true;

        while (running)
        {
            Console.Clear();
            PrintHeader("FLIGHT RESERVATION SYSTEM");
            await ExpireOverdueReservationsAsync(serviceProvider);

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
                        await new AircraftMenu(serviceProvider).ShowAsync();
                        break;
                    case "2":
                        await new AirportMenu(serviceProvider).ShowAsync();
                        break;
                    case "3":
                        await new FlightMenu(serviceProvider).ShowAsync();
                        break;
                    case "4":
                        await new PassengerMenu(serviceProvider).ShowAsync();
                        break;
                    case "5":
                        await new ReservationMenu(serviceProvider).ShowAsync();
                        break;
                    case "6":
                        await new TicketMenu(serviceProvider).ShowAsync();
                        break;
                    case "7":
                        await new FlightPriceRuleMenu(serviceProvider).ShowAsync();
                        break;
                    case "8":
                        await new ReportsMenu(serviceProvider).ShowAsync();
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
    }

    // Pending reservations that were not confirmed in time (or whose flight has departed)
    // are marked as Expired automatically and their seats are released.
    private static async Task ExpireOverdueReservationsAsync(IServiceProvider serviceProvider)
    {
        try
        {
            using var scope = serviceProvider.CreateScope();
            var reservationService = scope.ServiceProvider.GetRequiredService<IReservationService>();

            int expired = await reservationService.ExpireOverdueReservationsAsync();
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
}
