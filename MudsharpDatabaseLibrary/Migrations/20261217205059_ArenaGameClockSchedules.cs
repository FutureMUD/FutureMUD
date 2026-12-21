using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261217205059_ArenaGameClockSchedules : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "AutoScheduleGameDays",
            table: "ArenaEventTypes",
            type: "int(11)",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "AutoScheduleGameStart",
            table: "ArenaEventTypes",
            type: "varchar(255)",
            maxLength: 255,
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "GameStart",
            table: "ArenaEvents",
            type: "varchar(255)",
            maxLength: 255,
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "AutoScheduleGameDays",
            table: "ArenaEventTypes");

        migrationBuilder.DropColumn(
            name: "AutoScheduleGameStart",
            table: "ArenaEventTypes");

        migrationBuilder.DropColumn(
            name: "GameStart",
            table: "ArenaEvents");
    }
}
