using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261203015257_ScriptedEventChargenAssignment : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<ulong>(
            name: "AssignOnChargen",
            table: "ScriptedEvents",
            type: "bit(1)",
            nullable: false,
            defaultValue: 0ul);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "AssignOnChargen",
            table: "ScriptedEvents");
    }
}
