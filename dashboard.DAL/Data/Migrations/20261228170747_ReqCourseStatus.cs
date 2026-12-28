using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dashboard.DAL.Data.Migrations
{
    /// <inheritdoc />
    public partial class ReqCourseStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RequestCourseStatus",
                table: "Requestcourses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Requestcourses_CourseId",
                table: "Requestcourses",
                column: "CourseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Requestcourses_Courses_CourseId",
                table: "Requestcourses",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Requestcourses_Courses_CourseId",
                table: "Requestcourses");

            migrationBuilder.DropIndex(
                name: "IX_Requestcourses_CourseId",
                table: "Requestcourses");

            migrationBuilder.DropColumn(
                name: "RequestCourseStatus",
                table: "Requestcourses");
        }
    }
}
