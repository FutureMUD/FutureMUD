using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261231001523_MarketScoutingTicks : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "MarketScoutingTicksPerProgress",
            table: "Markets",
            type: "int",
            nullable: false,
            defaultValue: 1);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "MarketScoutingTicksPerProgress",
            table: "Markets");
    }
}
