using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class AssignmentCheck : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CheckedById",
                table: "Assignments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "WaitingForCheck",
                table: "Assignments",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CheckedById",
                table: "Assignments");

            migrationBuilder.DropColumn(
                name: "WaitingForCheck",
                table: "Assignments");
        }
    }
}
