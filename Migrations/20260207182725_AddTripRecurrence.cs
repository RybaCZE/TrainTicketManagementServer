using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddTripRecurrence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ParentTripId",
                table: "Trips",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RecurrenceDays",
                table: "Trips",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RecurrenceEndDate",
                table: "Trips",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RecurrenceIntervalDays",
                table: "Trips",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RecurrenceType",
                table: "Trips",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Trips_ParentTripId",
                table: "Trips",
                column: "ParentTripId");

            migrationBuilder.AddForeignKey(
                name: "FK_Trips_Trips_ParentTripId",
                table: "Trips",
                column: "ParentTripId",
                principalTable: "Trips",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Trips_Trips_ParentTripId",
                table: "Trips");

            migrationBuilder.DropIndex(
                name: "IX_Trips_ParentTripId",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "ParentTripId",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "RecurrenceDays",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "RecurrenceEndDate",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "RecurrenceIntervalDays",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "RecurrenceType",
                table: "Trips");
        }
    }
}
