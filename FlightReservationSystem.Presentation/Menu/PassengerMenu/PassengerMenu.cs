using static FlightReservationSystem.Presentation.Menu.ConsoleHelper;

namespace FlightReservationSystem.Presentation.Menu;

// Passenger Management (sərnişinlər)
public class PassengerMenu
{
    private readonly IServiceProvider _serviceProvider;

    public PassengerMenu(IServiceProvider serviceProvider)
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
            var passengerService = scope.ServiceProvider.GetRequiredService<IPassengerService>();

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

                        var result = await passengerService.CreatePassengerAsync(dto);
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

                        var result = await passengerService.UpdatePassengerAsync(id, dto);
                        PrintObject(result);
                        break;
                    }

                case "3":
                    {
                        int id = ReadInt("Passenger ID to delete: ");
                        await passengerService.DeletePassengerAsync(id);
                        Console.WriteLine("Passenger deleted successfully.");
                        break;
                    }

                case "4":
                    {
                        var result = await passengerService.GetAllPassengersAsync();
                        PrintList(result);
                        break;
                    }

                case "5":
                    {
                        int id = ReadInt("Passenger ID: ");
                        var result = await passengerService.GetPassengerByIdAsync(id);
                        PrintObject(result);
                        break;
                    }

                case "6":
                    {
                        string passport = ReadText("Passport number: ");
                        var result = await passengerService.GetPassengerByPassportNumberAsync(passport);
                        PrintObject(result);
                        break;
                    }

                case "7":
                    {
                        string search = ReadText("Name, passport number or email: ");
                        var result = await passengerService.SearchPassengersAsync(search);
                        PrintList(result);
                        break;
                    }

                case "8":
                    {
                        int id = ReadInt("Passenger ID: ");
                        var result = await passengerService.GetPassengerReservationsAsync(id);
                        PrintList(result);
                        break;
                    }

                case "9":
                    {
                        int id = ReadInt("Passenger ID: ");
                        var result = await passengerService.GetPassengerTicketsAsync(id);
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
