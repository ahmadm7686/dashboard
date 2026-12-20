using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dashboard.DAL.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCourseMaxGrades : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaxFinalExam",
                table: "Courses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MaxMidTerm",
                table: "Courses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MaxTermWork",
                table: "Courses",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxFinalExam",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "MaxMidTerm",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "MaxTermWork",
                table: "Courses");
        }
    }
}
