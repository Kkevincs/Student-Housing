using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class AddChoreScheduling : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "HowOften",
                table: "Chores",
                newName: "TimesPerWeek");

            migrationBuilder.AddColumn<int>(
                name: "EveryWeeks",
                table: "Chores",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HouseId",
                table: "Chores",
                type: "int",
                nullable: true);

            // HowOften was a number of days (1, 7, 14, 30). Turn it into times per week / every N weeks.
            // EveryWeeks is set first: MySQL uses the already-updated TimesPerWeek for later assignments.
            migrationBuilder.Sql(@"
                UPDATE Chores SET
                    EveryWeeks = CASE WHEN TimesPerWeek >= 28 THEN 4 WHEN TimesPerWeek >= 14 THEN 2 ELSE 1 END,
                    TimesPerWeek = CASE WHEN TimesPerWeek <= 1 THEN 7 WHEN TimesPerWeek < 7 THEN ROUND(7 / TimesPerWeek) ELSE 1 END;");

            // Existing chores belong to the house of the student who made them
            migrationBuilder.Sql(@"
                UPDATE Chores c JOIN Rooms r ON r.StudentId = c.StudentId
                SET c.HouseId = r.HouseId;");

            migrationBuilder.AddColumn<DateTime>(
                name: "Date",
                table: "Assignments",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "Availabilities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Type = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Availabilities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Availabilities_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Chores_HouseId",
                table: "Chores",
                column: "HouseId");

            migrationBuilder.CreateIndex(
                name: "IX_Availabilities_StudentId_Date",
                table: "Availabilities",
                columns: new[] { "StudentId", "Date" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Chores_Houses_HouseId",
                table: "Chores",
                column: "HouseId",
                principalTable: "Houses",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Chores_Houses_HouseId",
                table: "Chores");

            migrationBuilder.DropTable(
                name: "Availabilities");

            migrationBuilder.DropIndex(
                name: "IX_Chores_HouseId",
                table: "Chores");

            migrationBuilder.DropColumn(
                name: "EveryWeeks",
                table: "Chores");

            migrationBuilder.DropColumn(
                name: "HouseId",
                table: "Chores");

            migrationBuilder.DropColumn(
                name: "Date",
                table: "Assignments");

            migrationBuilder.RenameColumn(
                name: "TimesPerWeek",
                table: "Chores",
                newName: "HowOften");
        }
    }
}
