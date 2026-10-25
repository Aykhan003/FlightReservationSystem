using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlightReservationSystem.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class m_6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ---- Max lengths ----
            migrationBuilder.AlterColumn<string>(
                name: "Model",
                table: "Aircrafts",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "RegistrationNumber",
                table: "Aircrafts",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Airports",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "FlightNumber",
                table: "Flights",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            // ---- Decimal precision (prices stay decimal(18,2)) ----
            migrationBuilder.AlterColumn<decimal>(
                name: "DiscountPercentage",
                table: "FlightPriceRules",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            // ---- Ticket.FlightId ----
            migrationBuilder.AddColumn<int>(
                name: "FlightId",
                table: "Tickets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // Fill FlightId for existing tickets from their reservation.
            migrationBuilder.Sql(@"
UPDATE t SET t.FlightId = r.FlightId
FROM Tickets t
INNER JOIN Reservations r ON r.Id = t.ReservationId;");

            // Tickets of cancelled (2) / expired (3) reservations no longer hold a seat.
            migrationBuilder.Sql(@"
UPDATE t SET t.Status = 2
FROM Tickets t
INNER JOIN Reservations r ON r.Id = t.ReservationId
WHERE r.Status IN (2, 3) AND t.Status <> 2;");

            // If old data contains the same active seat twice on a flight, keep the oldest ticket.
            migrationBuilder.Sql(@"
WITH Duplicates AS (
    SELECT Id, ROW_NUMBER() OVER (PARTITION BY FlightId, SeatNumber ORDER BY Id) AS RowNo
    FROM Tickets
    WHERE Status <> 2
)
UPDATE Tickets SET Status = 2
WHERE Id IN (SELECT Id FROM Duplicates WHERE RowNo > 1);");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_FlightId",
                table: "Tickets",
                column: "FlightId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_FlightId_SeatNumber",
                table: "Tickets",
                columns: new[] { "FlightId", "SeatNumber" },
                unique: true,
                filter: "[Status] <> 2");

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_Flights_FlightId",
                table: "Tickets",
                column: "FlightId",
                principalTable: "Flights",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_Flights_FlightId",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_FlightId_SeatNumber",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_FlightId",
                table: "Tickets");

            migrationBuilder.DropColumn(
                name: "FlightId",
                table: "Tickets");

            migrationBuilder.AlterColumn<decimal>(
                name: "DiscountPercentage",
                table: "FlightPriceRules",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)",
                oldPrecision: 5,
                oldScale: 2);

            migrationBuilder.AlterColumn<string>(
                name: "FlightNumber",
                table: "Flights",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Airports",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "RegistrationNumber",
                table: "Aircrafts",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Model",
                table: "Aircrafts",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);
        }
    }
}
