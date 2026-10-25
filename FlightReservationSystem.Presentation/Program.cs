using FlightReservationSystem.DataAccess.Contexts;
using FlightReservationSystem.DataAccess.Interfaces;
using FlightReservationSystem.DataAccess.Repositories;
using FlightReservationSystem.Business.Services;
using Microsoft.Extensions.DependencyInjection;
using AutoMapper;

namespace FlightReservationSystem.Presentation;

public class Program
{
    public static async Task Main(string[] args)
    {
        var services = new ServiceCollection();

        // DbContext
        services.AddDbContext<FlightReservationSystemDbContext>();

        // Generic Repository
        services.AddScoped(
            typeof(IGenericRepository<>),
            typeof(GenericRepository<>));

        // Business Services
        services.AddScoped<AircraftService>();
        services.AddScoped<AirportService>();
        services.AddScoped<FlightService>();
        services.AddScoped<PassengerService>();
        services.AddScoped<ReservationService>();
        services.AddScoped<TicketService>();
        services.AddScoped<FlightPriceRuleService>();
        services.AddScoped<IMapper, Mapper>();

        var serviceProvider = services.BuildServiceProvider();

        using (serviceProvider)
        using (var scope = serviceProvider.CreateScope())
        {
            var aircraftService =
                scope.ServiceProvider.GetRequiredService<AircraftService>();

            var airportService =
                scope.ServiceProvider.GetRequiredService<AirportService>();

            var flightService =
                scope.ServiceProvider.GetRequiredService<FlightService>();

            var passengerService =
                scope.ServiceProvider.GetRequiredService<PassengerService>();

            var reservationService =
                scope.ServiceProvider.GetRequiredService<ReservationService>();

            var ticketService =
                scope.ServiceProvider.GetRequiredService<TicketService>();

            var flightPriceRuleService =
                scope.ServiceProvider.GetRequiredService<FlightPriceRuleService>();

            bool isRunning = true;
            while (isRunning)
            {
                Console.Clear();

                Console.WriteLine("==================================");
                Console.WriteLine("    FLIGHT RESERVATION SYSTEM");
                Console.WriteLine("==================================");
                Console.WriteLine("1. Aircraft Management");
                Console.WriteLine("2. Airport Management");
                Console.WriteLine("3. Flight Management");
                Console.WriteLine("4. Passenger Management");
                Console.WriteLine("5. Reservation Management");
                Console.WriteLine("6. Ticket Management");
                Console.WriteLine("7. Flight Price Rule Management");
                Console.WriteLine("8. Reports");
                Console.WriteLine("9. Exit");
                Console.WriteLine("==================================");
                Console.Write("Choose an option: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowManagementMenu("Aircraft Management");
                        break;

                    case "2":
                        ShowManagementMenu("Airport Management");
                        break;

                    case "3":
                        ShowManagementMenu("Flight Management");
                        break;

                    case "4":
                        ShowManagementMenu("Passenger Management");
                        break;

                    case "5":
                        ShowManagementMenu("Reservation Management");
                        break;

                    case "6":
                        ShowManagementMenu("Ticket Management");
                        break;

                    case "7":
                        ShowManagementMenu("Flight Price Rule Management");
                        break;

                    case "8":
                        ShowReportsMenu();
                        break;

                    case "9":
                        isRunning = false;
                        Console.WriteLine("Application closed.");
                        break;

                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        Pause();
                        break;
                }
            }
        }
    }

private static void ShowManagementMenu(string title)
    {
        bool isRunning = true;

        while (isRunning)
        {
            Console.Clear();

            Console.WriteLine("==================================");
            Console.WriteLine($"       {title.ToUpper()}");
            Console.WriteLine("==================================");
            Console.WriteLine("1. Add");
            Console.WriteLine("2. Update");
            Console.WriteLine("3. Delete");
            Console.WriteLine("4. List All");
            Console.WriteLine("5. Search by ID");
            Console.WriteLine("0. Back to Main Menu");
            Console.WriteLine("==================================");
            Console.Write("Choose an option: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ExecuteOperation(title, "Add");
                    break;

                case "2":
                    ExecuteOperation(title, "Update");
                    break;

                case "3":
                    ExecuteOperation(title, "Delete");
                    break;

                case "4":
                    ExecuteOperation(title, "List All");
                    break;

                case "5":
                    ExecuteOperation(title, "Search by ID");
                    break;

                case "0":
                    isRunning = false;
                    break;

                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    Pause();
                    break;
            }
        }
    }

    private static void ShowReportsMenu()
    {
        bool isRunning = true;

        while (isRunning)
        {
            Console.Clear();

            Console.WriteLine("==================================");
            Console.WriteLine("            REPORTS");
            Console.WriteLine("==================================");
            Console.WriteLine("1. List All Flights");
            Console.WriteLine("2. List All Reservations");
            Console.WriteLine("3. List All Tickets");
            Console.WriteLine("4. Flight Price Report");
            Console.WriteLine("5. Passenger Reservation Report");
            Console.WriteLine("0. Back to Main Menu");
            Console.WriteLine("==================================");
            Console.Write("Choose an option: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ExecuteOperation("Reports", "List All Flights");
                    break;

                case "2":
                    ExecuteOperation("Reports", "List All Reservations");
                    break;

                case "3":
                    ExecuteOperation("Reports", "List All Tickets");
                    break;

                case "4":
                    ExecuteOperation("Reports", "Flight Price Report");
                    break;

                case "5":
                    ExecuteOperation("Reports", "Passenger Reservation Report");
                    break;

                case "0":
                    isRunning = false;
                    break;

                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    Pause();
                    break;
            }
        }
    }

    private static void ExecuteOperation(string section, string operation)
    {
        Console.Clear();

        Console.WriteLine($"Section: {section}");
        Console.WriteLine($"Operation: {operation}");
        Console.WriteLine("----------------------------------");

        // Connect the selected operation to the appropriate service here.
        Console.WriteLine("This operation has not been connected to the service yet.");

        Pause();
    }

    private static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}
