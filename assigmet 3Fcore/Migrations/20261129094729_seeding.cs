using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace assigmet_3Fcore.Migrations
{
    /// <inheritdoc />
    public partial class seeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_courses_categories_CategoriesId",
                table: "courses");

            migrationBuilder.RenameColumn(
                name: "CategoriesId",
                table: "courses",
                newName: "CaategoriesId");

            migrationBuilder.RenameIndex(
                name: "IX_courses_CategoriesId",
                table: "courses",
                newName: "IX_courses_CaategoriesId");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "categories",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.InsertData(
                table: "categories",
                columns: new[] { "idCategories", "Id", "discription", "name" },
                values: new object[] { 1, null, "Top level", "Programming" });

            migrationBuilder.InsertData(
                table: "instructors",
                columns: new[] { "idInstructors", "Datajoin", "EmailAddress", "FullName", "boi" },
                values: new object[,]
                {
                    { 1, new DateTime(2014, 3, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "ahmed.com", "Ahmed", "backed instractor" },
                    { 2, new DateTime(2020, 8, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "samir.com", "samir", "FrontEnd instractor" },
                    { 3, new DateTime(2024, 4, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mahmoud.com", "Mahmoud", "Data analynais instractor" }
                });

            migrationBuilder.InsertData(
                table: "categories",
                columns: new[] { "idCategories", "Id", "discription", "name" },
                values: new object[] { 2, 1, "secondlevel", "Database" });

            migrationBuilder.InsertData(
                table: "courses",
                columns: new[] { "idCourses", "CaategoriesId", "Price", "PublidhedDate", "Title", "description", "iInstructorsId", "level" },
                values: new object[] { 1, 1, 4000m, new DateTime(2025, 12, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "basics", "learning Fundamintals of C#", 3, "one" });

            migrationBuilder.InsertData(
                table: "categories",
                columns: new[] { "idCategories", "Id", "discription", "name" },
                values: new object[,]
                {
                    { 3, 2, "threetlevel", "Asp.Net" },
                    { 4, 2, "threetleveldoubliction", "Asp.Net.core" }
                });

            migrationBuilder.InsertData(
                table: "courses",
                columns: new[] { "idCourses", "CaategoriesId", "Price", "PublidhedDate", "Title", "description", "iInstructorsId", "level" },
                values: new object[] { 2, 2, 6000m, new DateTime(2026, 3, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "oop", "learning class of C#", 2, "two" });

            migrationBuilder.InsertData(
                table: "categories",
                columns: new[] { "idCategories", "Id", "discription", "name" },
                values: new object[] { 5, 3, "threetleveldoubliction", "oop" });

            migrationBuilder.InsertData(
                table: "courses",
                columns: new[] { "idCourses", "CaategoriesId", "Price", "PublidhedDate", "Title", "description", "iInstructorsId", "level" },
                values: new object[,]
                {
                    { 3, 3, 4000m, new DateTime(2026, 4, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "sql", "learning Databas of C#", 1, "one" },
                    { 4, 4, 5000m, new DateTime(2026, 5, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "sQl2", "learning Database of C#", 2, "two" },
                    { 5, 5, 5000m, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "sql3", "learning Database of C#", 3, "three" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_courses_categories_CaategoriesId",
                table: "courses",
                column: "CaategoriesId",
                principalTable: "categories",
                principalColumn: "idCategories",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_courses_categories_CaategoriesId",
                table: "courses");

            migrationBuilder.DeleteData(
                table: "courses",
                keyColumn: "idCourses",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "courses",
                keyColumn: "idCourses",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "courses",
                keyColumn: "idCourses",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "courses",
                keyColumn: "idCourses",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "courses",
                keyColumn: "idCourses",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "idCategories",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "idCategories",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "instructors",
                keyColumn: "idInstructors",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "instructors",
                keyColumn: "idInstructors",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "instructors",
                keyColumn: "idInstructors",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "idCategories",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "idCategories",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "categories",
                keyColumn: "idCategories",
                keyValue: 1);

            migrationBuilder.RenameColumn(
                name: "CaategoriesId",
                table: "courses",
                newName: "CategoriesId");

            migrationBuilder.RenameIndex(
                name: "IX_courses_CaategoriesId",
                table: "courses",
                newName: "IX_courses_CategoriesId");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "categories",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_courses_categories_CategoriesId",
                table: "courses",
                column: "CategoriesId",
                principalTable: "categories",
                principalColumn: "idCategories",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
