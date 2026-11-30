using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace assigmet_3Fcore.Migrations
{
    /// <inheritdoc />
    public partial class tablesandrealationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "categories",
                columns: table => new
                {
                    idCategories = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    discription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categories", x => x.idCategories);
                    table.ForeignKey(
                        name: "FK_categories_categories_Id",
                        column: x => x.Id,
                        principalTable: "categories",
                        principalColumn: "idCategories",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "instructors",
                columns: table => new
                {
                    idInstructors = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmailAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    boi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Datajoin = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_instructors", x => x.idInstructors);
                });

            migrationBuilder.CreateTable(
                name: "students",
                columns: table => new
                {
                    idStudent = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_students", x => x.idStudent);
                });

            migrationBuilder.CreateTable(
                name: "courses",
                columns: table => new
                {
                    idCourses = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    level = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PublidhedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    iInstructorsId = table.Column<int>(type: "int", nullable: false),
                    CategoriesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_courses", x => x.idCourses);
                    table.ForeignKey(
                        name: "FK_courses_categories_CategoriesId",
                        column: x => x.CategoriesId,
                        principalTable: "categories",
                        principalColumn: "idCategories",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_courses_instructors_iInstructorsId",
                        column: x => x.iInstructorsId,
                        principalTable: "instructors",
                        principalColumn: "idInstructors",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "enrollMentsBetweenstudentandCourses",
                columns: table => new
                {
                    StudenttId = table.Column<int>(type: "int", nullable: false),
                    CoursesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_enrollMentsBetweenstudentandCourses", x => new { x.StudenttId, x.CoursesId });
                    table.ForeignKey(
                        name: "FK_enrollMentsBetweenstudentandCourses_courses_CoursesId",
                        column: x => x.CoursesId,
                        principalTable: "courses",
                        principalColumn: "idCourses",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_enrollMentsBetweenstudentandCourses_students_StudenttId",
                        column: x => x.StudenttId,
                        principalTable: "students",
                        principalColumn: "idStudent",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_categories_Id",
                table: "categories",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_courses_CategoriesId",
                table: "courses",
                column: "CategoriesId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_courses_iInstructorsId",
                table: "courses",
                column: "iInstructorsId");

            migrationBuilder.CreateIndex(
                name: "IX_enrollMentsBetweenstudentandCourses_CoursesId",
                table: "enrollMentsBetweenstudentandCourses",
                column: "CoursesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "enrollMentsBetweenstudentandCourses");

            migrationBuilder.DropTable(
                name: "courses");

            migrationBuilder.DropTable(
                name: "students");

            migrationBuilder.DropTable(
                name: "categories");

            migrationBuilder.DropTable(
                name: "instructors");
        }
    }
}
