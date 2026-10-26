using static FlightReservationSystem.Presentation.Menu.ConsoleHelper;

namespace FlightReservationSystem.Presentation.Menu;

// Airport Management (hava limanları)
public class AirportMenu
{
    private readonly IServiceProvider _serviceProvider;

    public AirportMenu(IServiceProvider serviceProvider)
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
            var airportService = scope.ServiceProvider.GetRequiredService<IAirportService>();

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

                        var result = await airportService.CreateAirportAsync(dto);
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

                        var result = await airportService.UpdateAirportAsync(id, dto);
                        PrintObject(result);
                        break;
                    }

                case "3":
                    {
                        int id = ReadInt("Airport ID to delete: ");
                        await airportService.DeleteAirportAsync(id);
                        Console.WriteLine("Airport deleted successfully.");
                        break;
                    }

                case "4":
                    {
                        var result = await airportService.GetAllAirportsAsync();
                        PrintList(result);
                        break;
                    }

                case "5":
                    {
                        int id = ReadInt("Airport ID: ");
                        var result = await airportService.GetAirportByIdAsync(id);
                        PrintObject(result);
                        break;
                    }

                case "6":
                    {
                        string code = ReadText("Airport code: ");
                        var result = await airportService.GetAirportsByCodeAsync(code);
                        PrintObject(result);
                        break;
                    }

                case "7":
                    {
                        string city = ReadText("City: ");
                        var result = await airportService.GetAirportsByCityAsync(city);
                        PrintList(result);
                        break;
                    }

                case "8":
                    {
                        string country = ReadText("Country: ");
                        var result = await airportService.GetAirportsByCountryAsync(country);
                        PrintList(result);
                        break;
                    }

                case "9":
                    {
                        string term = ReadText("Search text: ");
                        var result = await airportService.SearchAirportsAsync(term);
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
}
