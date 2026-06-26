using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JournalApi.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "EducationTypes",
                columns: new[] { "Id", "Value" },
                values: new object[,]
                {
                    { 1, "Очная" },
                    { 2, "Заочная" },
                    { 3, "Очно-заочная" }
                });

            migrationBuilder.InsertData(
                table: "EmployeePosts",
                columns: new[] { "Id", "Post" },
                values: new object[,]
                {
                    { 1, "Администратор" },
                    { 2, "Преподаватель" },
                    { 3, "Куратор" }
                });

            migrationBuilder.InsertData(
                table: "Grades",
                columns: new[] { "Id", "Value" },
                values: new object[,]
                {
                    { 1, "5" },
                    { 2, "4" },
                    { 3, "3" },
                    { 4, "2" }
                });

            migrationBuilder.InsertData(
                table: "LessonTypes",
                columns: new[] { "Id", "Value" },
                values: new object[,]
                {
                    { 1, "Лекция" },
                    { 2, "Практика" },
                    { 3, "Лабораторная" },
                    { 4, "Экзамен/зачет" }
                });

            migrationBuilder.InsertData(
                table: "Specialities",
                columns: new[] { "Id", "Description", "Value" },
                values: new object[,]
                {
                    { 1, "Информационные системы и программирование", "09.02.07" },
                    { 2, "Сетевое и системное администрирование", "09.02.06" },
                    { 3, "Дизайн", "54.02.01" }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "Birthday", "Login", "Name", "Password", "Patronymic", "Phone", "PostId", "Salary", "Surname" },
                values: new object[] { 1, new DateOnly(1990, 1, 1), "admin", "Администратор", "$2a$11$mR6wY76uIfeq6XWw1w9HhOfbN0B3jH84iW1S93xIuW7.k5l77uWqG", "Главный", "+70000000000", 1, 0m, "Системный" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "EducationTypes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "EducationTypes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "EducationTypes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "EmployeePosts",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "EmployeePosts",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Grades",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "LessonTypes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "LessonTypes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "LessonTypes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "LessonTypes",
                keyColumn: "Id",
                keyValue: 4);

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

            migrationBuilder.DeleteData(
                table: "EmployeePosts",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
