using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261228062248_TableGameWagers : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "TableGameLicences",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                RoomId = table.Column<long>(type: "bigint", nullable: false),
                SurfaceId = table.Column<long>(type: "bigint", nullable: false),
                RulesId = table.Column<long>(type: "bigint", nullable: false),
                Revision = table.Column<int>(type: "int", nullable: false),
                CurrencyId = table.Column<long>(type: "bigint", nullable: false),
                MaximumUnit = table.Column<decimal>(type: "decimal(58,29)", precision: 58, scale: 29, nullable: false),
                InvitationOnly = table.Column<ulong>(type: "bit(1)", nullable: false),
                EligibilityProgId = table.Column<long>(type: "bigint", nullable: true),
                Keeper = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PRIMARY", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "TableGameWagers",
            columns: table => new
            {
                RoundKey = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                    .Annotation("MySql:CharSet", "ascii"),
                Seat = table.Column<int>(type: "int", nullable: false),
                ComponentId = table.Column<long>(type: "bigint", nullable: false),
                CharacterId = table.Column<long>(type: "bigint", nullable: false),
                BodyId = table.Column<long>(type: "bigint", nullable: false),
                LicenceId = table.Column<long>(type: "bigint", nullable: false),
                RulesId = table.Column<long>(type: "bigint", nullable: false),
                Revision = table.Column<int>(type: "int", nullable: false),
                CurrencyId = table.Column<long>(type: "bigint", nullable: false),
                Unit = table.Column<decimal>(type: "decimal(58,29)", precision: 58, scale: 29, nullable: false),
                Quantum = table.Column<decimal>(type: "decimal(58,29)", precision: 58, scale: 29, nullable: false),
                Reserved = table.Column<decimal>(type: "decimal(58,29)", precision: 58, scale: 29, nullable: false),
                Committed = table.Column<decimal>(type: "decimal(58,29)", precision: 58, scale: 29, nullable: false),
                Award = table.Column<decimal>(type: "decimal(58,29)", precision: 58, scale: 29, nullable: true),
                Result = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: true)
                    .Annotation("MySql:CharSet", "ascii"),
                FundedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                SettledAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                CollectedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                CollectionKey = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true)
                    .Annotation("MySql:CharSet", "ascii")
            },
            constraints: table =>
            {
                table.PrimaryKey("PRIMARY", x => new { x.RoundKey, x.Seat });
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_TableGameLicences_RoomId_SurfaceId_RulesId",
            table: "TableGameLicences",
            columns: new[] { "RoomId", "SurfaceId", "RulesId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TableGameWagers_CharacterId_CollectedAt_CurrencyId",
            table: "TableGameWagers",
            columns: new[] { "CharacterId", "CollectedAt", "CurrencyId" });

        migrationBuilder.CreateIndex(
            name: "IX_TableGameWagers_CharacterId_FundedAt",
            table: "TableGameWagers",
            columns: new[] { "CharacterId", "FundedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_TableGameWagers_RoundKey_CharacterId",
            table: "TableGameWagers",
            columns: new[] { "RoundKey", "CharacterId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TableGameWagers_SettledAt_ComponentId",
            table: "TableGameWagers",
            columns: new[] { "SettledAt", "ComponentId" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "TableGameLicences");

        migrationBuilder.DropTable(
            name: "TableGameWagers");
    }
}
