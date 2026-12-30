using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261229193533_ManagedTableHandling : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Handling",
            table: "TableGameLicences",
            type: "varchar(1000)",
            maxLength: 1000,
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "Handling",
            table: "GamingTables",
            type: "varchar(1000)",
            maxLength: 1000,
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "Handling",
            table: "GamingRounds",
            type: "varchar(1000)",
            maxLength: 1000,
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "Handling",
            table: "GamingOperations",
            type: "varchar(1000)",
            maxLength: 1000,
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "GamingTrickRecords",
            columns: table => new
            {
                RoundKey = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                    .Annotation("MySql:CharSet", "ascii"),
                SubjectId = table.Column<long>(type: "bigint", nullable: false),
                BodyId = table.Column<long>(type: "bigint", nullable: false),
                RoomId = table.Column<long>(type: "bigint", nullable: false),
                EquipmentId = table.Column<long>(type: "bigint", nullable: false),
                Seat = table.Column<int>(type: "int", nullable: false),
                Act = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                    .Annotation("MySql:CharSet", "ascii"),
                Result = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                    .Annotation("MySql:CharSet", "ascii"),
                Transfer = table.Column<string>(type: "varchar(320)", maxLength: 320, nullable: true)
                    .Annotation("MySql:CharSet", "ascii"),
                ResolvedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PRIMARY", x => new { x.RoundKey, x.SubjectId });
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "GamingWitnesses",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                RoundKey = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                    .Annotation("MySql:CharSet", "ascii"),
                SubjectId = table.Column<long>(type: "bigint", nullable: false),
                WitnessId = table.Column<long>(type: "bigint", nullable: false),
                LawId = table.Column<long>(type: "bigint", nullable: true),
                AuthorityId = table.Column<long>(type: "bigint", nullable: true),
                RoomId = table.Column<long>(type: "bigint", nullable: false),
                GameTime = table.Column<string>(type: "text", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Account = table.Column<string>(type: "text", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Recognised = table.Column<ulong>(type: "bit(1)", nullable: false),
                Completed = table.Column<ulong>(type: "bit(1)", nullable: false),
                ObservedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                ReportedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                Reporter = table.Column<string>(type: "text", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PRIMARY", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_GamingTrickRecords_ResolvedAt",
            table: "GamingTrickRecords",
            column: "ResolvedAt");

        migrationBuilder.CreateIndex(
            name: "IX_GamingWitnesses_AuthorityId_ReportedAt",
            table: "GamingWitnesses",
            columns: new[] { "AuthorityId", "ReportedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_GamingWitnesses_RoundKey_SubjectId_WitnessId",
            table: "GamingWitnesses",
            columns: new[] { "RoundKey", "SubjectId", "WitnessId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_GamingWitnesses_WitnessId_ReportedAt_ObservedAt",
            table: "GamingWitnesses",
            columns: new[] { "WitnessId", "ReportedAt", "ObservedAt" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "GamingTrickRecords");

        migrationBuilder.DropTable(
            name: "GamingWitnesses");

        migrationBuilder.DropColumn(
            name: "Handling",
            table: "TableGameLicences");

        migrationBuilder.DropColumn(
            name: "Handling",
            table: "GamingTables");

        migrationBuilder.DropColumn(
            name: "Handling",
            table: "GamingRounds");

        migrationBuilder.DropColumn(
            name: "Handling",
            table: "GamingOperations");
    }
}
