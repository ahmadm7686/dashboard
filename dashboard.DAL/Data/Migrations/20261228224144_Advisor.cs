using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace dashboard.DAL.Data.Migrations
{
    /// <inheritdoc />
    public partial class Advisor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AdvisorId",
                table: "Students",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Advisor",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InstractorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Advisor", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Advisor_Instractors_InstractorId",
                        column: x => x.InstractorId,
                        principalTable: "Instractors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Students_AdvisorId",
                table: "Students",
                column: "AdvisorId");

            migrationBuilder.CreateIndex(
                name: "IX_Advisor_InstractorId",
                table: "Advisor",
                column: "InstractorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Advisor_AdvisorId",
                table: "Students",
                column: "AdvisorId",
                principalTable: "Advisor",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Advisor_AdvisorId",
                table: "Students");

            migrationBuilder.DropTable(
                name: "Advisor");

            migrationBuilder.DropIndex(
                name: "IX_Students_AdvisorId",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "AdvisorId",
                table: "Students");
        }
    }
}
