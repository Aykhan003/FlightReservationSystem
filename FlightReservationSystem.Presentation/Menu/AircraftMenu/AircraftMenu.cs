using static FlightReservationSystem.Presentation.Menu.ConsoleHelper;

namespace FlightReservationSystem.Presentation.Menu;

// Aircraft Management (təyyarələr)
public class AircraftMenu
{
    private readonly IServiceProvider _serviceProvider;

    public AircraftMenu(IServiceProvider serviceProvider)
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
            var aircraftService = scope.ServiceProvider.GetRequiredService<IAircraftService>();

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

                        var result = await aircraftService.CreateAircraftAsync(dto);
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

                        var result = await aircraftService.UpdateAircraftAsync(id, dto);
                        PrintObject(result);
                        break;
                    }

                case "3":
                    {
                        int id = ReadInt("Aircraft ID to delete: ");
                        await aircraftService.DeleteAircraftAsync(id);
                        Console.WriteLine("Aircraft deleted successfully.");
                        break;
                    }

                case "4":
                    {
                        var result = await aircraftService.GetAllAircraftsAsync();
                        PrintList(result);
                        break;
                    }

                case "5":
                    {
                        int id = ReadInt("Aircraft ID: ");
                        var result = await aircraftService.GetAircraftByIdAsync(id);
                        PrintObject(result);
                        break;
                    }

                case "6":
                    {
                        var status = ReadEnum<AircraftStatus>("Aircraft status");
                        var result = await aircraftService.GetAircraftsByStatusAsync(status);
                        PrintList(result);
                        break;
                    }

                case "7":
                    {
                        int id = ReadInt("Aircraft ID: ");
                        var result = await aircraftService.GetAircraftFlights(id);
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
}
