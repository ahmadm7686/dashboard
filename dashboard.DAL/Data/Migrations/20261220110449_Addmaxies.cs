using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dashboard.DAL.Data.Migrations
{
    /// <inheritdoc />
    public partial class Addmaxies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaxPracticalFinalExam",
                table: "Courses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MaxPracticalMidTerm",
                table: "Courses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MaxPracticalTermWork",
                table: "Courses",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxPracticalFinalExam",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "MaxPracticalMidTerm",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "MaxPracticalTermWork",
                table: "Courses");
        }
    }
}
