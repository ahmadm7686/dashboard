using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dashboard.DAL.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSemesterYear : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AcademicYear",
                table: "StudentCourses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Semester",
                table: "StudentCourses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "AcademicYear",
                table: "Requestcourses",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Semester",
                table: "Requestcourses",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AcademicYear",
                table: "StudentCourses");

            migrationBuilder.DropColumn(
                name: "Semester",
                table: "StudentCourses");

            migrationBuilder.DropColumn(
                name: "AcademicYear",
                table: "Requestcourses");

            migrationBuilder.DropColumn(
                name: "Semester",
                table: "Requestcourses");
        }
    }
}
