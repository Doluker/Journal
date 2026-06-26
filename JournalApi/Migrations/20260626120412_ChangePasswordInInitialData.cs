using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JournalApi.Migrations
{
    /// <inheritdoc />
    public partial class ChangePasswordInInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Specialities",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Specialities",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Specialities",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$0MEGnsJSVGdRniGwCXab6eonec6mAYM/2cBUN/C8vzx1KZaM.I3mW");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$mR6wY76uIfeq6XWw1w9HhOfbN0B3jH84iW1S93xIuW7.k5l77uWqG");

            migrationBuilder.InsertData(
                table: "Specialities",
                columns: new[] { "Id", "Description", "Value" },
                values: new object[,]
                {
                    { 1, "Информационные системы и программирование", "09.02.07" },
                    { 2, "Сетевое и системное администрирование", "09.02.06" },
                    { 3, "Дизайн", "54.02.01" }
                });
        }
    }
}
