using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TicketManagement.Migrations
{
    /// <inheritdoc />
    public partial class CleanStart : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_Seats_SeatId",
                table: "Reservations");

            migrationBuilder.DropForeignKey(
                name: "FK_Trips_Trains_TrainId",
                table: "Trips");

            migrationBuilder.DropForeignKey(
                name: "FK_Wagons_Trips_TripId",
                table: "Wagons");

            migrationBuilder.DropTable(
                name: "Seats");

            migrationBuilder.DropIndex(
                name: "IX_Wagons_TripId",
                table: "Wagons");

            migrationBuilder.DropIndex(
                name: "IX_Reservations_SeatId",
                table: "Reservations");

            migrationBuilder.DeleteData(
                table: "Wagons",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Wagons",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Trains",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DropColumn(
                name: "PriceMultiplier",
                table: "Wagons");

            migrationBuilder.DropColumn(
                name: "WagonClass",
                table: "Wagons");

            migrationBuilder.DropColumn(
                name: "BasePrice",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "TrainType",
                table: "Trains");

            migrationBuilder.DropColumn(
                name: "SeatId",
                table: "Reservations");

            migrationBuilder.RenameColumn(
                name: "WagonNumber",
                table: "Wagons",
                newName: "TrainId");

            migrationBuilder.RenameColumn(
                name: "TripId",
                table: "Wagons",
                newName: "Number");

            migrationBuilder.RenameColumn(
                name: "DepartureTime",
                table: "Trips",
                newName: "StartDate");

            migrationBuilder.RenameColumn(
                name: "ArrivalTime",
                table: "Trips",
                newName: "EndDate");

            migrationBuilder.RenameColumn(
                name: "PricePaid",
                table: "Reservations",
                newName: "Price");

            migrationBuilder.AddColumn<int>(
                name: "SeatNumber",
                table: "Reservations",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WagonNumber",
                table: "Reservations",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Stops",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TripId = table.Column<int>(type: "integer", nullable: false),
                    StationName = table.Column<string>(type: "text", nullable: false),
                    ArrivalTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DepartureTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stops", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Stops_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TripId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Price = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tickets_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Username = table.Column<string>(type: "text", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    Role = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "$2a$11$rAoupbvyEcEo7/4Pp5iWOOBft.764biJdL6SEn7j08TPx0kXYRPa.", "Admin", "admin" },
                    { 2, "$2a$11$7piY9Fn1NQFDGNEHCXWWsOjntluuSKCOT5r3k6UV3J4I.XRqKk42m", "Cashier", "cashier" },
                    { 3, "$2a$11$OVYJs1ZQwPN3qZHuEg24Z..MfeEQDalWBm542UZeJM3BkGZSJRb.u", "Conductor", "conductor" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Wagons_TrainId",
                table: "Wagons",
                column: "TrainId");

            migrationBuilder.CreateIndex(
                name: "IX_Stops_TripId",
                table: "Stops",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_TripId",
                table: "Tickets",
                column: "TripId");

            migrationBuilder.AddForeignKey(
                name: "FK_Trips_Trains_TrainId",
                table: "Trips",
                column: "TrainId",
                principalTable: "Trains",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Wagons_Trains_TrainId",
                table: "Wagons",
                column: "TrainId",
                principalTable: "Trains",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Trips_Trains_TrainId",
                table: "Trips");

            migrationBuilder.DropForeignKey(
                name: "FK_Wagons_Trains_TrainId",
                table: "Wagons");

            migrationBuilder.DropTable(
                name: "Stops");

            migrationBuilder.DropTable(
                name: "Tickets");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Wagons_TrainId",
                table: "Wagons");

            migrationBuilder.DropColumn(
                name: "SeatNumber",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "WagonNumber",
                table: "Reservations");

            migrationBuilder.RenameColumn(
                name: "TrainId",
                table: "Wagons",
                newName: "WagonNumber");

            migrationBuilder.RenameColumn(
                name: "Number",
                table: "Wagons",
                newName: "TripId");

            migrationBuilder.RenameColumn(
                name: "StartDate",
                table: "Trips",
                newName: "DepartureTime");

            migrationBuilder.RenameColumn(
                name: "EndDate",
                table: "Trips",
                newName: "ArrivalTime");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "Reservations",
                newName: "PricePaid");

            migrationBuilder.AddColumn<decimal>(
                name: "PriceMultiplier",
                table: "Wagons",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "WagonClass",
                table: "Wagons",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "BasePrice",
                table: "Trips",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "TrainType",
                table: "Trains",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "SeatId",
                table: "Reservations",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Seats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    WagonId = table.Column<int>(type: "integer", nullable: false),
                    IsReserved = table.Column<bool>(type: "boolean", nullable: false),
                    IsWindowSeat = table.Column<bool>(type: "boolean", nullable: false),
                    SeatNumber = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Seats", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Seats_Wagons_WagonId",
                        column: x => x.WagonId,
                        principalTable: "Wagons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Trains",
                columns: new[] { "Id", "Name", "TrainNumber", "TrainType" },
                values: new object[] { 1, "Prague Express", "IC 101", "InterCity" });

            migrationBuilder.InsertData(
                table: "Trips",
                columns: new[] { "Id", "ArrivalTime", "BasePrice", "DepartureTime", "Destination", "Origin", "TrainId" },
                values: new object[] { 1, new DateTime(2026, 2, 10, 11, 30, 0, 0, DateTimeKind.Utc), 250m, new DateTime(2026, 2, 10, 8, 0, 0, 0, DateTimeKind.Utc), "Ostrava", "Prague", 1 });

            migrationBuilder.InsertData(
                table: "Wagons",
                columns: new[] { "Id", "PriceMultiplier", "SeatCount", "TripId", "WagonClass", "WagonNumber" },
                values: new object[,]
                {
                    { 1, 1.5m, 30, 1, "First Class", 1 },
                    { 2, 1.0m, 60, 1, "Second Class", 2 }
                });

            migrationBuilder.InsertData(
                table: "Seats",
                columns: new[] { "Id", "IsReserved", "IsWindowSeat", "SeatNumber", "WagonId" },
                values: new object[,]
                {
                    { 1, false, true, "1A", 1 },
                    { 2, false, false, "2A", 1 },
                    { 3, false, false, "3A", 1 },
                    { 4, false, true, "4A", 1 },
                    { 5, false, true, "5A", 1 },
                    { 6, false, false, "6A", 1 },
                    { 7, false, false, "7A", 1 },
                    { 8, false, true, "8A", 1 },
                    { 9, false, true, "9A", 1 },
                    { 10, false, false, "10A", 1 },
                    { 11, false, false, "11A", 1 },
                    { 12, false, true, "12A", 1 },
                    { 13, false, true, "13A", 1 },
                    { 14, false, false, "14A", 1 },
                    { 15, false, false, "15A", 1 },
                    { 16, false, true, "16A", 1 },
                    { 17, false, true, "17A", 1 },
                    { 18, false, false, "18A", 1 },
                    { 19, false, false, "19A", 1 },
                    { 20, false, true, "20A", 1 },
                    { 21, false, true, "21A", 1 },
                    { 22, false, false, "22A", 1 },
                    { 23, false, false, "23A", 1 },
                    { 24, false, true, "24A", 1 },
                    { 25, false, true, "25A", 1 },
                    { 26, false, false, "26A", 1 },
                    { 27, false, false, "27A", 1 },
                    { 28, false, true, "28A", 1 },
                    { 29, false, true, "29A", 1 },
                    { 30, false, false, "30A", 1 },
                    { 31, false, true, "1B", 2 },
                    { 32, false, false, "2B", 2 },
                    { 33, false, false, "3B", 2 },
                    { 34, false, true, "4B", 2 },
                    { 35, false, true, "5B", 2 },
                    { 36, false, false, "6B", 2 },
                    { 37, false, false, "7B", 2 },
                    { 38, false, true, "8B", 2 },
                    { 39, false, true, "9B", 2 },
                    { 40, false, false, "10B", 2 },
                    { 41, false, false, "11B", 2 },
                    { 42, false, true, "12B", 2 },
                    { 43, false, true, "13B", 2 },
                    { 44, false, false, "14B", 2 },
                    { 45, false, false, "15B", 2 },
                    { 46, false, true, "16B", 2 },
                    { 47, false, true, "17B", 2 },
                    { 48, false, false, "18B", 2 },
                    { 49, false, false, "19B", 2 },
                    { 50, false, true, "20B", 2 },
                    { 51, false, true, "21B", 2 },
                    { 52, false, false, "22B", 2 },
                    { 53, false, false, "23B", 2 },
                    { 54, false, true, "24B", 2 },
                    { 55, false, true, "25B", 2 },
                    { 56, false, false, "26B", 2 },
                    { 57, false, false, "27B", 2 },
                    { 58, false, true, "28B", 2 },
                    { 59, false, true, "29B", 2 },
                    { 60, false, false, "30B", 2 },
                    { 61, false, false, "31B", 2 },
                    { 62, false, true, "32B", 2 },
                    { 63, false, true, "33B", 2 },
                    { 64, false, false, "34B", 2 },
                    { 65, false, false, "35B", 2 },
                    { 66, false, true, "36B", 2 },
                    { 67, false, true, "37B", 2 },
                    { 68, false, false, "38B", 2 },
                    { 69, false, false, "39B", 2 },
                    { 70, false, true, "40B", 2 },
                    { 71, false, true, "41B", 2 },
                    { 72, false, false, "42B", 2 },
                    { 73, false, false, "43B", 2 },
                    { 74, false, true, "44B", 2 },
                    { 75, false, true, "45B", 2 },
                    { 76, false, false, "46B", 2 },
                    { 77, false, false, "47B", 2 },
                    { 78, false, true, "48B", 2 },
                    { 79, false, true, "49B", 2 },
                    { 80, false, false, "50B", 2 },
                    { 81, false, false, "51B", 2 },
                    { 82, false, true, "52B", 2 },
                    { 83, false, true, "53B", 2 },
                    { 84, false, false, "54B", 2 },
                    { 85, false, false, "55B", 2 },
                    { 86, false, true, "56B", 2 },
                    { 87, false, true, "57B", 2 },
                    { 88, false, false, "58B", 2 },
                    { 89, false, false, "59B", 2 },
                    { 90, false, true, "60B", 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Wagons_TripId",
                table: "Wagons",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_SeatId",
                table: "Reservations",
                column: "SeatId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Seats_WagonId",
                table: "Seats",
                column: "WagonId");

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_Seats_SeatId",
                table: "Reservations",
                column: "SeatId",
                principalTable: "Seats",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Trips_Trains_TrainId",
                table: "Trips",
                column: "TrainId",
                principalTable: "Trains",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Wagons_Trips_TripId",
                table: "Wagons",
                column: "TripId",
                principalTable: "Trips",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
