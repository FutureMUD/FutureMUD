using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261215071042_TerrainSurfaceHazards : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "GroundHazard",
            table: "Terrains",
            type: "text",
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "LayerNames",
            table: "Terrains",
            type: "text",
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "EntryWarning",
            table: "Liquids",
            type: "text",
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "GroundHazard",
            table: "Terrains");

        migrationBuilder.DropColumn(
            name: "LayerNames",
            table: "Terrains");

        migrationBuilder.DropColumn(
            name: "EntryWarning",
            table: "Liquids");
    }
}
