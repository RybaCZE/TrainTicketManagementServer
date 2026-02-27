using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace TicketManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddRouteTemplates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RouteTemplateId",
                table: "Trips",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "RouteTemplates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    TrainId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RouteTemplates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RouteTemplates_Trains_TrainId",
                        column: x => x.TrainId,
                        principalTable: "Trains",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RouteTemplateStops",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RouteTemplateId = table.Column<int>(type: "integer", nullable: false),
                    StationId = table.Column<int>(type: "integer", nullable: false),
                    ArrivalOffsetMinutes = table.Column<int>(type: "integer", nullable: false),
                    DepartureOffsetMinutes = table.Column<int>(type: "integer", nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RouteTemplateStops", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RouteTemplateStops_RouteTemplates_RouteTemplateId",
                        column: x => x.RouteTemplateId,
                        principalTable: "RouteTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RouteTemplateStops_Stations_StationId",
                        column: x => x.StationId,
                        principalTable: "Stations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RouteTemplateTickets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RouteTemplateId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Price = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RouteTemplateTickets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RouteTemplateTickets_RouteTemplates_RouteTemplateId",
                        column: x => x.RouteTemplateId,
                        principalTable: "RouteTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RouteTemplates_TrainId",
                table: "RouteTemplates",
                column: "TrainId");

            migrationBuilder.CreateIndex(
                name: "IX_RouteTemplateStops_RouteTemplateId",
                table: "RouteTemplateStops",
                column: "RouteTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_RouteTemplateStops_StationId",
                table: "RouteTemplateStops",
                column: "StationId");

            migrationBuilder.CreateIndex(
                name: "IX_RouteTemplateTickets_RouteTemplateId",
                table: "RouteTemplateTickets",
                column: "RouteTemplateId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RouteTemplateStops");

            migrationBuilder.DropTable(
                name: "RouteTemplateTickets");

            migrationBuilder.DropTable(
                name: "RouteTemplates");

            migrationBuilder.DropColumn(
                name: "RouteTemplateId",
                table: "Trips");
        }
    }
}
