using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace api.Migrations
{
    /// <inheritdoc />
    public partial class AddPendingChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5cfb074f-e7d3-46ad-8873-72e1c3db365c");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "91a425e2-09ac-483a-b13b-ab920fa891a3");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "d7b7a3b0-3f4b-4e7a-9c9a-1b2b3c4d5e6f", null, "Admin", "ADMIN" },
                    { "e8b7a3b0-3f4b-4e7a-9c9a-1b2b3c4d5e7g", null, "User", "USER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "d7b7a3b0-3f4b-4e7a-9c9a-1b2b3c4d5e6f");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "e8b7a3b0-3f4b-4e7a-9c9a-1b2b3c4d5e7g");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "5cfb074f-e7d3-46ad-8873-72e1c3db365c", null, "Admin", "ADMIN" },
                    { "91a425e2-09ac-483a-b13b-ab920fa891a3", null, "User", "USER" }
                });
        }
    }
}
