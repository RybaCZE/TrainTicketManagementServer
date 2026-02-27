using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TicketManagement.Migrations
{
    /// <inheritdoc />
    public partial class InitialTrainSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Trains",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TrainNumber = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    TrainType = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trains", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Trips",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TrainId = table.Column<int>(type: "integer", nullable: false),
                    Origin = table.Column<string>(type: "text", nullable: false),
                    Destination = table.Column<string>(type: "text", nullable: false),
                    DepartureTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ArrivalTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    BasePrice = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trips", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Trips_Trains_TrainId",
                        column: x => x.TrainId,
                        principalTable: "Trains",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Wagons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TripId = table.Column<int>(type: "integer", nullable: false),
                    WagonNumber = table.Column<int>(type: "integer", nullable: false),
                    WagonClass = table.Column<string>(type: "text", nullable: false),
                    SeatCount = table.Column<int>(type: "integer", nullable: false),
                    PriceMultiplier = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wagons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Wagons_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Seats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    WagonId = table.Column<int>(type: "integer", nullable: false),
                    SeatNumber = table.Column<string>(type: "text", nullable: false),
                    IsWindowSeat = table.Column<bool>(type: "boolean", nullable: false),
                    IsReserved = table.Column<bool>(type: "boolean", nullable: false)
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

            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TripId = table.Column<int>(type: "integer", nullable: false),
                    SeatId = table.Column<int>(type: "integer", nullable: false),
                    PassengerName = table.Column<string>(type: "text", nullable: false),
                    PassengerEmail = table.Column<string>(type: "text", nullable: false),
                    PassengerPhone = table.Column<string>(type: "text", nullable: true),
                    ReservedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsPaid = table.Column<bool>(type: "boolean", nullable: false),
                    PricePaid = table.Column<decimal>(type: "numeric", nullable: false),
                    ReservationCode = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reservations_Seats_SeatId",
                        column: x => x.SeatId,
                        principalTable: "Seats",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reservations_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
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
                name: "IX_Reservations_SeatId",
                table: "Reservations",
                column: "SeatId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_TripId",
                table: "Reservations",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_Seats_WagonId",
                table: "Seats",
                column: "WagonId");

            migrationBuilder.CreateIndex(
                name: "IX_Trips_TrainId",
                table: "Trips",
                column: "TrainId");

            migrationBuilder.CreateIndex(
                name: "IX_Wagons_TripId",
                table: "Wagons",
                column: "TripId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reservations");

            migrationBuilder.DropTable(
                name: "Seats");

            migrationBuilder.DropTable(
                name: "Wagons");

            migrationBuilder.DropTable(
                name: "Trips");

            migrationBuilder.DropTable(
                name: "Trains");
        }
    }
}
