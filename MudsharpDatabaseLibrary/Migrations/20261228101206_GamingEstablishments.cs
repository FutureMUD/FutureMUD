using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261228101206_GamingEstablishments : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "GamingBookings",
            columns: table => new
            {
                Id = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                    .Annotation("MySql:CharSet", "ascii"),
                VenueId = table.Column<long>(type: "bigint", nullable: false),
                SurfaceId = table.Column<long>(type: "bigint", nullable: false),
                HostId = table.Column<long>(type: "bigint", nullable: false),
                ActiveHostId = table.Column<long>(type: "bigint", nullable: true),
                JobId = table.Column<long>(type: "bigint", nullable: true),
                ContractId = table.Column<long>(type: "bigint", nullable: true),
                ShopId = table.Column<long>(type: "bigint", nullable: false),
                CurrencyId = table.Column<long>(type: "bigint", nullable: false),
                Fee = table.Column<decimal>(type: "decimal(58,29)", precision: 58, scale: 29, nullable: false),
                Window = table.Column<long>(type: "bigint", nullable: false),
                Lesson = table.Column<ulong>(type: "bit(1)", nullable: false),
                SlotKey = table.Column<string>(type: "varchar(48)", maxLength: 48, nullable: true)
                    .Annotation("MySql:CharSet", "ascii"),
                LessonKey = table.Column<string>(type: "varchar(48)", maxLength: 48, nullable: true)
                    .Annotation("MySql:CharSet", "ascii"),
                GuestId = table.Column<long>(type: "bigint", nullable: true),
                RoundKey = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true)
                    .Annotation("MySql:CharSet", "ascii"),
                StartedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                CheckedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                PlayedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                WitnessedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                ReleasedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                EarnedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                CollectedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                CollectionKey = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true)
                    .Annotation("MySql:CharSet", "ascii")
            },
            constraints: table =>
            {
                table.PrimaryKey("PRIMARY", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "GamingVenues",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Name = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Enabled = table.Column<ulong>(type: "bit(1)", nullable: false),
                KeeperId = table.Column<long>(type: "bigint", nullable: true),
                CalendarId = table.Column<long>(type: "bigint", nullable: true),
                Opens = table.Column<int>(type: "int", nullable: false),
                Closes = table.Column<int>(type: "int", nullable: false),
                ShopId = table.Column<long>(type: "bigint", nullable: true),
                JobListingId = table.Column<long>(type: "bigint", nullable: true),
                HostProgId = table.Column<long>(type: "bigint", nullable: true),
                LessonPrompt = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Fee = table.Column<decimal>(type: "decimal(58,29)", precision: 58, scale: 29, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PRIMARY", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "GamingTables",
            columns: table => new
            {
                SurfaceId = table.Column<long>(type: "bigint", nullable: false),
                RoomId = table.Column<long>(type: "bigint", nullable: false),
                VenueId = table.Column<long>(type: "bigint", nullable: false),
                Label = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Service = table.Column<string>(type: "varchar(16)", maxLength: 16, nullable: false)
                    .Annotation("MySql:CharSet", "ascii"),
                RegularId = table.Column<long>(type: "bigint", nullable: true),
                ScheduledRegular = table.Column<ulong>(type: "bit(1)", nullable: false),
                SponsorClanId = table.Column<long>(type: "bigint", nullable: true),
                RegularSponsors = table.Column<ulong>(type: "bit(1)", nullable: false),
                MinimumUnit = table.Column<decimal>(type: "decimal(58,29)", precision: 58, scale: 29, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PRIMARY", x => x.SurfaceId);
                table.ForeignKey(
                    name: "FK_GamingTables_GamingVenues_VenueId",
                    column: x => x.VenueId,
                    principalTable: "GamingVenues",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "GamingTableGames",
            columns: table => new
            {
                SurfaceId = table.Column<long>(type: "bigint", nullable: false),
                RulesId = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PRIMARY", x => new { x.SurfaceId, x.RulesId });
                table.ForeignKey(
                    name: "FK_GamingTableGames_GamingTables_SurfaceId",
                    column: x => x.SurfaceId,
                    principalTable: "GamingTables",
                    principalColumn: "SurfaceId",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_GamingBookings_ActiveHostId",
            table: "GamingBookings",
            column: "ActiveHostId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_GamingBookings_HostId_CollectedAt",
            table: "GamingBookings",
            columns: new[] { "HostId", "CollectedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_GamingBookings_LessonKey",
            table: "GamingBookings",
            column: "LessonKey",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_GamingBookings_SlotKey",
            table: "GamingBookings",
            column: "SlotKey",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_GamingBookings_SurfaceId_RoundKey",
            table: "GamingBookings",
            columns: new[] { "SurfaceId", "RoundKey" });

        migrationBuilder.CreateIndex(
            name: "IX_GamingBookings_VenueId_EarnedAt_ReleasedAt",
            table: "GamingBookings",
            columns: new[] { "VenueId", "EarnedAt", "ReleasedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_GamingTables_RoomId_Label",
            table: "GamingTables",
            columns: new[] { "RoomId", "Label" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_GamingTables_VenueId",
            table: "GamingTables",
            column: "VenueId");

        migrationBuilder.CreateIndex(
            name: "IX_GamingVenues_Name",
            table: "GamingVenues",
            column: "Name",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "GamingBookings");

        migrationBuilder.DropTable(
            name: "GamingTableGames");

        migrationBuilder.DropTable(
            name: "GamingTables");

        migrationBuilder.DropTable(
            name: "GamingVenues");
    }
}
