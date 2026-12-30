using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261229032754_StaffedGamingAndFacilitySecurity : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "HouseEarnings",
            table: "GamingRounds",
            type: "decimal(58,29)",
            precision: 58,
            scale: 29,
            nullable: true);

        migrationBuilder.AddColumn<decimal>(
            name: "HouseFee",
            table: "GamingOperations",
            type: "decimal(58,29)",
            precision: 58,
            scale: 29,
            nullable: false,
            defaultValue: 0m);

        migrationBuilder.AddColumn<ulong>(
            name: "Professional",
            table: "GamingOperations",
            type: "bit(1)",
            nullable: false,
            defaultValue: 0ul);

        migrationBuilder.AddColumn<long>(
            name: "SecuritySiteId",
            table: "GamingOperations",
            type: "bigint",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "SecuritySites",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Name = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Version = table.Column<int>(type: "int", nullable: false),
                Enabled = table.Column<ulong>(type: "bit(1)", nullable: false),
                HostType = table.Column<int>(type: "int", nullable: false),
                HostId = table.Column<long>(type: "bigint", nullable: true),
                PrincipalId = table.Column<long>(type: "bigint", nullable: true),
                PropertyId = table.Column<long>(type: "bigint", nullable: true),
                CalendarId = table.Column<long>(type: "bigint", nullable: true),
                Opens = table.Column<int>(type: "int", nullable: false),
                Closes = table.Column<int>(type: "int", nullable: false),
                Orders = table.Column<int>(type: "int", nullable: false),
                ConsentProgId = table.Column<long>(type: "bigint", nullable: true),
                AdmissionProgId = table.Column<long>(type: "bigint", nullable: true),
                EntranceId = table.Column<long>(type: "bigint", nullable: true),
                StreetId = table.Column<long>(type: "bigint", nullable: true),
                InvitationOnly = table.Column<ulong>(type: "bit(1)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PRIMARY", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "SecurityPosts",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                SiteId = table.Column<long>(type: "bigint", nullable: false),
                Name = table.Column<string>(type: "varchar(80)", maxLength: 80, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                RoomId = table.Column<long>(type: "bigint", nullable: true),
                SurfaceId = table.Column<long>(type: "bigint", nullable: true),
                WorkerId = table.Column<long>(type: "bigint", nullable: true),
                JobListingId = table.Column<long>(type: "bigint", nullable: true),
                Duty = table.Column<int>(type: "int", nullable: false),
                Orders = table.Column<int>(type: "int", nullable: false),
                Required = table.Column<ulong>(type: "bit(1)", nullable: false),
                AcceptWorkers = table.Column<ulong>(type: "bit(1)", nullable: false),
                Route = table.Column<string>(type: "varchar(800)", maxLength: 800, nullable: false)
                    .Annotation("MySql:CharSet", "ascii")
            },
            constraints: table =>
            {
                table.PrimaryKey("PRIMARY", x => x.Id);
                table.ForeignKey(
                    name: "FK_SecurityPosts_SecuritySites_SiteId",
                    column: x => x.SiteId,
                    principalTable: "SecuritySites",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "SecurityRecords",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                SiteId = table.Column<long>(type: "bigint", nullable: false),
                SiteVersion = table.Column<int>(type: "int", nullable: false),
                RoomId = table.Column<long>(type: "bigint", nullable: true),
                ActorId = table.Column<long>(type: "bigint", nullable: false),
                SubjectId = table.Column<long>(type: "bigint", nullable: true),
                Kind = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                    .Annotation("MySql:CharSet", "ascii"),
                Detail = table.Column<string>(type: "text", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                RecordedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                ExpiresAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                Shift = table.Column<long>(type: "bigint", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PRIMARY", x => x.Id);
                table.ForeignKey(
                    name: "FK_SecurityRecords_SecuritySites_SiteId",
                    column: x => x.SiteId,
                    principalTable: "SecuritySites",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_GamingOperations_SecuritySiteId",
            table: "GamingOperations",
            column: "SecuritySiteId");

        migrationBuilder.CreateIndex(
            name: "IX_SecurityPosts_JobListingId",
            table: "SecurityPosts",
            column: "JobListingId");

        migrationBuilder.CreateIndex(
            name: "IX_SecurityPosts_RoomId",
            table: "SecurityPosts",
            column: "RoomId");

        migrationBuilder.CreateIndex(
            name: "IX_SecurityPosts_SiteId_Name",
            table: "SecurityPosts",
            columns: new[] { "SiteId", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SecurityRecords_SiteId_RecordedAt",
            table: "SecurityRecords",
            columns: new[] { "SiteId", "RecordedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_SecurityRecords_SiteId_SubjectId_Kind_ExpiresAt",
            table: "SecurityRecords",
            columns: new[] { "SiteId", "SubjectId", "Kind", "ExpiresAt" });

        migrationBuilder.CreateIndex(
            name: "IX_SecuritySites_HostType_HostId",
            table: "SecuritySites",
            columns: new[] { "HostType", "HostId" });

        migrationBuilder.CreateIndex(
            name: "IX_SecuritySites_Name",
            table: "SecuritySites",
            column: "Name",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_GamingOperations_SecuritySites_SecuritySiteId",
            table: "GamingOperations",
            column: "SecuritySiteId",
            principalTable: "SecuritySites",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_GamingOperations_SecuritySites_SecuritySiteId",
            table: "GamingOperations");

        migrationBuilder.DropTable(
            name: "SecurityPosts");

        migrationBuilder.DropTable(
            name: "SecurityRecords");

        migrationBuilder.DropTable(
            name: "SecuritySites");

        migrationBuilder.DropIndex(
            name: "IX_GamingOperations_SecuritySiteId",
            table: "GamingOperations");

        migrationBuilder.DropColumn(
            name: "HouseEarnings",
            table: "GamingRounds");

        migrationBuilder.DropColumn(
            name: "HouseFee",
            table: "GamingOperations");

        migrationBuilder.DropColumn(
            name: "Professional",
            table: "GamingOperations");

        migrationBuilder.DropColumn(
            name: "SecuritySiteId",
            table: "GamingOperations");
    }
}
