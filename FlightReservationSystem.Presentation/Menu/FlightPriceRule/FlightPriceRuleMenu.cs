using static FlightReservationSystem.Presentation.Menu.ConsoleHelper;

namespace FlightReservationSystem.Presentation.Menu;

// Flight Price Rule Management (qiymət qaydaları)
public class FlightPriceRuleMenu
{
    private readonly IServiceProvider _serviceProvider;

    public FlightPriceRuleMenu(IServiceProvider serviceProvider)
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
            var flightPriceRuleService = scope.ServiceProvider.GetRequiredService<IFlightPriceRuleService>();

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

                        var result = await flightPriceRuleService.AddFlightPriceRuleAsync(dto);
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

                        var result = await flightPriceRuleService.UpdateFlightPriceRuleAsync(id, dto);
                        PrintObject(result);
                        break;
                    }

                case "3":
                    {
                        int id = ReadInt("Price rule ID to delete: ");
                        await flightPriceRuleService.RemoveFlightPriceRuleAsync(id);
                        Console.WriteLine("Price rule deleted successfully.");
                        break;
                    }

                case "4":
                    {
                        var result = await flightPriceRuleService.GetAllFlightPriceRulesAsync();
                        PrintList(result);
                        break;
                    }

                case "5":
                    {
                        int id = ReadInt("Price rule ID: ");
                        var result = await flightPriceRuleService.GetFlightPriceRuleByIdAsync(id);
                        PrintObject(result);
                        break;
                    }

                case "6":
                    {
                        int id = ReadInt("Flight ID: ");
                        var result = await flightPriceRuleService.GetFlightPriceRulesByFlightIdAsync(id);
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
