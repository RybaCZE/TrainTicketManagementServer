using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TicketManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddArchivedTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ArchivedTrips",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OriginalId = table.Column<int>(type: "integer", nullable: false),
                    TrainId = table.Column<int>(type: "integer", nullable: false),
                    TripDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ArchivedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArchivedTrips", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ArchivedReservations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OriginalId = table.Column<int>(type: "integer", nullable: false),
                    ArchivedTripId = table.Column<int>(type: "integer", nullable: false),
                    PassengerName = table.Column<string>(type: "text", nullable: true),
                    PassengerEmail = table.Column<string>(type: "text", nullable: true),
                    PassengerPhone = table.Column<string>(type: "text", nullable: true),
                    Price = table.Column<decimal>(type: "numeric", nullable: false),
                    ReservationCode = table.Column<string>(type: "text", nullable: true),
                    IsPaid = table.Column<bool>(type: "boolean", nullable: false),
                    WagonNumber = table.Column<int>(type: "integer", nullable: true),
                    SeatRow = table.Column<int>(type: "integer", nullable: true),
                    SeatColumn = table.Column<int>(type: "integer", nullable: true),
                    ReservedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArchivedReservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArchivedReservations_ArchivedTrips_ArchivedTripId",
                        column: x => x.ArchivedTripId,
                        principalTable: "ArchivedTrips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ArchivedStops",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ArchivedTripId = table.Column<int>(type: "integer", nullable: false),
                    StationId = table.Column<int>(type: "integer", nullable: false),
                    ArrivalTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DepartureTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArchivedStops", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArchivedStops_ArchivedTrips_ArchivedTripId",
                        column: x => x.ArchivedTripId,
                        principalTable: "ArchivedTrips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ArchivedTickets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ArchivedTripId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: true),
                    Price = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArchivedTickets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArchivedTickets_ArchivedTrips_ArchivedTripId",
                        column: x => x.ArchivedTripId,
                        principalTable: "ArchivedTrips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ArchivedReservations_ArchivedTripId",
                table: "ArchivedReservations",
                column: "ArchivedTripId");

            migrationBuilder.CreateIndex(
                name: "IX_ArchivedStops_ArchivedTripId",
                table: "ArchivedStops",
                column: "ArchivedTripId");

            migrationBuilder.CreateIndex(
                name: "IX_ArchivedTickets_ArchivedTripId",
                table: "ArchivedTickets",
                column: "ArchivedTripId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ArchivedReservations");

            migrationBuilder.DropTable(
                name: "ArchivedStops");

            migrationBuilder.DropTable(
                name: "ArchivedTickets");

            migrationBuilder.DropTable(
                name: "ArchivedTrips");
        }
    }
}
