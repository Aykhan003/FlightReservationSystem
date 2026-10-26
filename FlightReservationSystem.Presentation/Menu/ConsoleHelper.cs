namespace FlightReservationSystem.Presentation.Menu;

// Shared console input/output methods used by all menus.
public static class ConsoleHelper
{
    public static void PrintHeader(string title)
    {
        Console.WriteLine("==========================================");
        Console.WriteLine($"       {title}");
        Console.WriteLine("==========================================");
    }

    public static string ReadText(string message)
    {
        Console.Write(message);
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    public static int ReadInt(string message)
    {
        while (true)
        {
            string input = ReadText(message);

            if (int.TryParse(input, out int value))
                return value;

            Console.WriteLine("Please enter a valid integer.");
        }
    }

    public static decimal ReadDecimal(string message)
    {
        while (true)
        {
            string input = ReadText(message);

            if (decimal.TryParse(input, out decimal value))
                return value;

            Console.WriteLine("Please enter a valid number.");
        }
    }

    public static decimal? ReadOptionalDecimal(string message)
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

    public static DateTime ReadDateTime(string description)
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

    public static T ReadEnum<T>(string description)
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

    public static void PrintObject<T>(T item)
    {
        Console.WriteLine();
        Console.WriteLine(JsonSerializer.Serialize(
            item,
            new JsonSerializerOptions
            {
                WriteIndented = true
            }));
    }

    public static void PrintList<T>(IEnumerable<T> items)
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

    public static void ShowError(Exception ex)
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

    public static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }
}
