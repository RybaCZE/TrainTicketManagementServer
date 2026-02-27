using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketManagement.Migrations
{
    /// <inheritdoc />
    public partial class update : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$3/taBzvO4h9IeDn8p8NXaObRdWjblvMKHz0k9RQubKXzwgFBrJOiy");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "$2a$11$3/taBzvO4h9IeDn8p8NXaObRdWjblvMKHz0k9RQubKXzwgFBrJOiy");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "$2a$11$3/taBzvO4h9IeDn8p8NXaObRdWjblvMKHz0k9RQubKXzwgFBrJOiy");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$rAoupbvyEcEo7/4Pp5iWOOBft.764biJdL6SEn7j08TPx0kXYRPa.");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "$2a$11$7piY9Fn1NQFDGNEHCXWWsOjntluuSKCOT5r3k6UV3J4I.XRqKk42m");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "$2a$11$OVYJs1ZQwPN3qZHuEg24Z..MfeEQDalWBm542UZeJM3BkGZSJRb.u");
        }
    }
}
