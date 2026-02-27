using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TicketManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddWagonInheritance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "InheritFromTemplate",
                table: "Wagons",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "TemplateId",
                table: "Wagons",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Wagons_TemplateId",
                table: "Wagons",
                column: "TemplateId");

            migrationBuilder.AddForeignKey(
                name: "FK_Wagons_Wagons_TemplateId",
                table: "Wagons",
                column: "TemplateId",
                principalTable: "Wagons",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Wagons_Wagons_TemplateId",
                table: "Wagons");

            migrationBuilder.DropIndex(
                name: "IX_Wagons_TemplateId",
                table: "Wagons");

            migrationBuilder.DropColumn(
                name: "InheritFromTemplate",
                table: "Wagons");

            migrationBuilder.DropColumn(
                name: "TemplateId",
                table: "Wagons");

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 2, "$2a$11$3/taBzvO4h9IeDn8p8NXaObRdWjblvMKHz0k9RQubKXzwgFBrJOiy", "Cashier", "cashier" },
                    { 3, "$2a$11$3/taBzvO4h9IeDn8p8NXaObRdWjblvMKHz0k9RQubKXzwgFBrJOiy", "Conductor", "conductor" }
                });
        }
    }
}
