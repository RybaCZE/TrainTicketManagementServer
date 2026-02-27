using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketManagement.Migrations
{
    /// <inheritdoc />
    public partial class WagonFreeformLayout : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "SeatsPerRow",
                table: "Wagons",
                newName: "GridRows");

            migrationBuilder.RenameColumn(
                name: "Rows",
                table: "Wagons",
                newName: "GridColumns");

            migrationBuilder.AddColumn<string>(
                name: "SeatLayout",
                table: "Wagons",
                type: "jsonb",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SeatLayout",
                table: "Wagons");

            migrationBuilder.RenameColumn(
                name: "GridRows",
                table: "Wagons",
                newName: "SeatsPerRow");

            migrationBuilder.RenameColumn(
                name: "GridColumns",
                table: "Wagons",
                newName: "Rows");
        }
    }
}
