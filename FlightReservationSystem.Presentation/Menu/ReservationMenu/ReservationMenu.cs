using static FlightReservationSystem.Presentation.Menu.ConsoleHelper;

namespace FlightReservationSystem.Presentation.Menu;

// Reservation Management (rezervasiyalar)
public class ReservationMenu
{
    private readonly IServiceProvider _serviceProvider;

    public ReservationMenu(IServiceProvider serviceProvider)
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
            var reservationService = scope.ServiceProvider.GetRequiredService<IReservationService>();

            Console.Clear();
            PrintHeader("RESERVATION MANAGEMENT");

            Console.WriteLine("1. Create Reservation");
            Console.WriteLine("2. Update Reservation");
            Console.WriteLine("3. Delete Reservation");
            Console.WriteLine("4. List All Reservations");
            Console.WriteLine("5. Search Reservation by ID");
            Console.WriteLine("6. Search Reservation by Code");
            Console.WriteLine("7. Confirm Reservation");
            Console.WriteLine("8. Cancel Reservation");
            Console.WriteLine("9. List Reservations by Passenger ID");
            Console.WriteLine("10. List Reservations by Flight ID");
            Console.WriteLine("11. List Reservations by Status");
            Console.WriteLine("12. Expire Reservation");
            Console.WriteLine("13. List Reservations by Date Interval");
            Console.WriteLine("0. Back");

            switch (ReadText("Choose an option: "))
            {
                case "1":
                    {
                        var dto = ReadReservationDto();
                        var result = await reservationService.CreateReservationAsync(dto);
                        PrintObject(result);
                        break;
                    }

                case "2":
                    {
                        int id = ReadInt("Reservation ID: ");
                        var dto = ReadReservationDto();
                        var result = await reservationService.UpdateReservationAsync(id, dto);
                        PrintObject(result);
                        break;
                    }

                case "3":
                    {
                        int id = ReadInt("Reservation ID to delete: ");
                        await reservationService.DeleteReservationAsync(id);
                        Console.WriteLine("Reservation deleted successfully.");
                        break;
                    }

                case "4":
                    {
                        var result = await reservationService.GetAllReservationsAsync();
                        PrintList(result);
                        break;
                    }

                case "5":
                    {
                        int id = ReadInt("Reservation ID: ");
                        var result = await reservationService.GetReservationByIdAsync(id);
                        PrintObject(result);
                        break;
                    }

                case "6":
                    {
                        string code = ReadText("Reservation code: ");
                        var result = await reservationService.GetReservationByCodeAsync(code);
                        PrintObject(result);
                        break;
                    }

                case "7":
                    {
                        int id = ReadInt("Reservation ID to confirm: ");
                        var result = await reservationService.ConfirmReservationAsync(id);
                        PrintObject(result);
                        break;
                    }

                case "8":
                    {
                        int id = ReadInt("Reservation ID to cancel: ");

                        var dto = new CancelReservationDto
                        {
                            Reason = ReadText("Cancellation reason: ")
                        };

                        var result = await reservationService.CancelReservationAsync(id, dto);
                        PrintObject(result);
                        break;
                    }

                case "9":
                    {
                        int id = ReadInt("Passenger ID: ");
                        var result = await reservationService.GetReservationsByPassengerIdAsync(id);
                        PrintList(result);
                        break;
                    }

                case "10":
                    {
                        int id = ReadInt("Flight ID: ");
                        var result = await reservationService.GetReservationsByFlightIdAsync(id);
                        PrintList(result);
                        break;
                    }

                case "11":
                    {
                        var status = ReadEnum<ReservationStatus>("Reservation status");
                        var result = await reservationService.GetReservationsByStatusAsync(status);
                        PrintList(result);
                        break;
                    }

                case "12":
                    {
                        int id = ReadInt("Reservation ID to expire: ");
                        var result = await reservationService.ExpireReservationAsync(id);
                        PrintObject(result);
                        break;
                    }

                case "13":
                    {
                        DateTime start = ReadDateTime("Start date and time");
                        DateTime end = ReadDateTime("End date and time");
                        var result = await reservationService.GetReservationsByDateIntervalAsync(start, end);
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

    private static CreateReservationDto ReadReservationDto()
    {
        int passengerId = ReadInt("Passenger ID: ");
        int flightId = ReadInt("Flight ID: ");
        int ticketCount = ReadInt("Number of tickets: ");

        var tickets = new List<ReservationTicketRequestDto>();

        for (int i = 0; i < ticketCount; i++)
        {
            Console.WriteLine($"\nTicket {i + 1}");

            tickets.Add(new ReservationTicketRequestDto
            {
                SeatNumber = ReadText("Seat number (e.g. 1A): "),
                ClassType = ReadEnum<ClassType>("Ticket class")
            });
        }

        return new CreateReservationDto
        {
            PassengerId = passengerId,
            FlightId = flightId,
            Tickets = tickets
        };
    }
}
