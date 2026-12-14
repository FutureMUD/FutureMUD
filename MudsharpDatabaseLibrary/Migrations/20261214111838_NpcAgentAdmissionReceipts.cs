using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261214111838_NpcAgentAdmissionReceipts : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<long>(
            name: "ReviewThroughUtcTicks",
            table: "NpcAgentRequestReservations",
            type: "bigint(20)",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ThinkingLevel",
            table: "NpcAgentRequestReservations",
            type: "varchar(16)",
            maxLength: 16,
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ReviewThroughUtcTicks",
            table: "NpcAgentRequestReservations");

        migrationBuilder.DropColumn(
            name: "ThinkingLevel",
            table: "NpcAgentRequestReservations");
    }
}
