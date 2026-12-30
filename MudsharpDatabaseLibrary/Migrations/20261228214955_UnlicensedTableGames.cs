using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261228214955_UnlicensedTableGames : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<long>(
            name: "LicenceId",
            table: "TableGameWagers",
            type: "bigint",
            nullable: true,
            oldClrType: typeof(long),
            oldType: "bigint");

        migrationBuilder.CreateTable(
            name: "GamingOperations",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Name = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Version = table.Column<int>(type: "int", nullable: false),
                Enabled = table.Column<ulong>(type: "bit(1)", nullable: false),
                RoomId = table.Column<long>(type: "bigint", nullable: true),
                SurfaceId = table.Column<long>(type: "bigint", nullable: true),
                RulesId = table.Column<long>(type: "bigint", nullable: true),
                Revision = table.Column<int>(type: "int", nullable: false),
                CalendarId = table.Column<long>(type: "bigint", nullable: true),
                Opens = table.Column<int>(type: "int", nullable: false),
                Closes = table.Column<int>(type: "int", nullable: false),
                CurrencyId = table.Column<long>(type: "bigint", nullable: true),
                MaximumUnit = table.Column<decimal>(type: "decimal(58,29)", precision: 58, scale: 29, nullable: false),
                KeeperId = table.Column<long>(type: "bigint", nullable: true),
                KeeperProgId = table.Column<long>(type: "bigint", nullable: true),
                AdmissionProgId = table.Column<long>(type: "bigint", nullable: true),
                PropertyId = table.Column<long>(type: "bigint", nullable: true),
                LawId = table.Column<long>(type: "bigint", nullable: true),
                AllowNpcs = table.Column<ulong>(type: "bit(1)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PRIMARY", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "GamingRounds",
            columns: table => new
            {
                RoundKey = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                    .Annotation("MySql:CharSet", "ascii"),
                SittingKey = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                    .Annotation("MySql:CharSet", "ascii"),
                RoomId = table.Column<long>(type: "bigint", nullable: false),
                SurfaceId = table.Column<long>(type: "bigint", nullable: false),
                Equipment = table.Column<string>(type: "text", nullable: false)
                    .Annotation("MySql:CharSet", "ascii"),
                RulesId = table.Column<long>(type: "bigint", nullable: false),
                Revision = table.Column<int>(type: "int", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                LicenceId = table.Column<long>(type: "bigint", nullable: true),
                OperationId = table.Column<long>(type: "bigint", nullable: true),
                OperationVersion = table.Column<int>(type: "int", nullable: true),
                KeeperId = table.Column<long>(type: "bigint", nullable: true),
                LawId = table.Column<long>(type: "bigint", nullable: true),
                AuthorityId = table.Column<long>(type: "bigint", nullable: true),
                Terms = table.Column<string>(type: "text", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                GameTime = table.Column<string>(type: "text", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                FundedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PRIMARY", x => x.RoundKey);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "GamingObservations",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                SittingKey = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                    .Annotation("MySql:CharSet", "ascii"),
                RoundKey = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                    .Annotation("MySql:CharSet", "ascii"),
                KeeperId = table.Column<long>(type: "bigint", nullable: false),
                AuthorityId = table.Column<long>(type: "bigint", nullable: false),
                WitnessId = table.Column<long>(type: "bigint", nullable: false),
                Account = table.Column<string>(type: "text", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Recognised = table.Column<ulong>(type: "bit(1)", nullable: false),
                ObservedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                ReportedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                Reporter = table.Column<string>(type: "text", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PRIMARY", x => x.Id);
                table.ForeignKey(
                    name: "FK_GamingObservations_GamingRounds_RoundKey",
                    column: x => x.RoundKey,
                    principalTable: "GamingRounds",
                    principalColumn: "RoundKey",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_GamingObservations_AuthorityId_ReportedAt",
            table: "GamingObservations",
            columns: new[] { "AuthorityId", "ReportedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_GamingObservations_RoundKey",
            table: "GamingObservations",
            column: "RoundKey");

        migrationBuilder.CreateIndex(
            name: "IX_GamingObservations_SittingKey_KeeperId_AuthorityId_WitnessId",
            table: "GamingObservations",
            columns: new[] { "SittingKey", "KeeperId", "AuthorityId", "WitnessId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_GamingObservations_WitnessId_ReportedAt_ObservedAt",
            table: "GamingObservations",
            columns: new[] { "WitnessId", "ReportedAt", "ObservedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_GamingOperations_Name",
            table: "GamingOperations",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_GamingOperations_SurfaceId_RulesId",
            table: "GamingOperations",
            columns: new[] { "SurfaceId", "RulesId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_GamingRounds_OperationId_FundedAt",
            table: "GamingRounds",
            columns: new[] { "OperationId", "FundedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_GamingRounds_SittingKey_KeeperId_AuthorityId",
            table: "GamingRounds",
            columns: new[] { "SittingKey", "KeeperId", "AuthorityId" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "GamingObservations");

        migrationBuilder.DropTable(
            name: "GamingOperations");

        migrationBuilder.DropTable(
            name: "GamingRounds");

        migrationBuilder.AlterColumn<long>(
            name: "LicenceId",
            table: "TableGameWagers",
            type: "bigint",
            nullable: false,
            defaultValue: 0L,
            oldClrType: typeof(long),
            oldType: "bigint",
            oldNullable: true);
    }
}
