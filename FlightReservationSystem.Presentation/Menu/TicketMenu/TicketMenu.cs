using static FlightReservationSystem.Presentation.Menu.ConsoleHelper;

namespace FlightReservationSystem.Presentation.Menu;

// Ticket Management (biletlər)
public class TicketMenu
{
    private readonly IServiceProvider _serviceProvider;

    public TicketMenu(IServiceProvider serviceProvider)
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
            var ticketService = scope.ServiceProvider.GetRequiredService<ITicketService>();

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

                        var result = await ticketService.BookTicketAsync(dto);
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

                        var result = await ticketService.CancelTicketAsync(id, dto);
                        PrintObject(result);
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
                        int id = ReadInt("Ticket ID: ");
                        var result = await ticketService.GetTicketByIdAsync(id);
                        PrintObject(result);
                        break;
                    }

                case "5":
                    {
                        int id = ReadInt("Reservation ID: ");
                        var result = await ticketService.GetTicketsByReservationId(id);
                        PrintList(result);
                        break;
                    }

                case "6":
                    {
                        int id = ReadInt("Flight ID: ");
                        var result = await ticketService.GetTicketsByFlightId(id);
                        PrintList(result);
                        break;
                    }

                case "7":
                    {
                        var status = ReadEnum<TicketStatus>("Ticket status");
                        var result = await ticketService.GetTicketsByStatus(status);
                        PrintList(result);
                        break;
                    }

                case "8":
                    {
                        int reservationId = ReadInt("Reservation ID: ");
                        string seatNumber = ReadText("Seat number: ");

                        bool available = await ticketService.ValidateSeatAvailabilityAsync(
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
}
