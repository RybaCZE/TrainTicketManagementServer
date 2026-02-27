using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketManagement.Migrations
{
    /// <inheritdoc />
    public partial class WagonSeatGrid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SeatCount",
                table: "Wagons",
                newName: "SeatsPerRow");

            migrationBuilder.RenameColumn(
                name: "SeatNumber",
                table: "Reservations",
                newName: "SeatRow");

            migrationBuilder.AddColumn<int>(
                name: "Rows",
                table: "Wagons",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SeatColumn",
                table: "Reservations",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Rows",
                table: "Wagons");

            migrationBuilder.DropColumn(
                name: "SeatColumn",
                table: "Reservations");

            migrationBuilder.RenameColumn(
                name: "SeatsPerRow",
                table: "Wagons",
                newName: "SeatCount");

            migrationBuilder.RenameColumn(
                name: "SeatRow",
                table: "Reservations",
                newName: "SeatNumber");
        }
    }
}
