using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261226074424_MaintenanceHistoryRetention : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Retention",
            table: "ServerMaintenanceTasks",
            type: "text",
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<long>(
            name: "HospitalRequestId",
            table: "EmploymentActionSteps",
            type: "bigint(20)",
            nullable: true);

        migrationBuilder.AddColumn<bool>(
            name: "HasRetainedAttribution",
            table: "Characters",
            type: "tinyint(1)",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<DateTime>(
            name: "LegacyResultsRecordedUtc",
            table: "AuctionHouses",
            type: "datetime(6)",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "EstateAuctionEvidence",
            columns: table => new
            {
                AuctionHouseId = table.Column<long>(type: "bigint(20)", nullable: false),
                EstateId = table.Column<long>(type: "bigint(20)", nullable: false),
                AssetId = table.Column<long>(type: "bigint", nullable: false),
                AssetType = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                HadUnsold = table.Column<bool>(type: "tinyint(1)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EstateAuctionEvidence", x => new { x.AuctionHouseId, x.EstateId, x.AssetId, x.AssetType });
                table.ForeignKey(
                    name: "FK_EstateAuctionEvidence_AuctionHouses_AuctionHouseId",
                    column: x => x.AuctionHouseId,
                    principalTable: "AuctionHouses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_EstateAuctionEvidence_Estates_EstateId",
                    column: x => x.EstateId,
                    principalTable: "Estates",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_ShopperLogs_ShopperId_DateTime_Id",
            table: "ShopperLogs",
            columns: new[] { "ShopperId", "DateTime", "Id" });

        migrationBuilder.CreateIndex(
            name: "IX_ShopperLogs_ShopperId_LogType_DateTime_Id",
            table: "ShopperLogs",
            columns: new[] { "ShopperId", "LogType", "DateTime", "Id" })
            .Annotation("MySql:IndexPrefixLength", new[] { 0, 32, 0, 0 });

        migrationBuilder.CreateIndex(
            name: "IX_RestaurantTableSessions_History",
            table: "RestaurantTableSessions",
            columns: new[] { "Status", "Id", "ClosedAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_RestaurantOrders_History",
            table: "RestaurantOrders",
            columns: new[] { "OrderType", "Id", "LastUpdatedAtUtc", "Status" });

        migrationBuilder.CreateIndex(
            name: "IX_HospitalServiceRequests_History",
            table: "HospitalServiceRequests",
            columns: new[] { "CompletedAtUtc", "Id" });

        migrationBuilder.CreateIndex(
            name: "IX_EmploymentActionSteps_HospitalRequestId_StepType",
            table: "EmploymentActionSteps",
            columns: new[] { "HospitalRequestId", "StepType" });

        migrationBuilder.CreateIndex(
            name: "IX_CharacterLog_IsPlayerCharacter_Time_Id",
            table: "CharacterLog",
            columns: new[] { "IsPlayerCharacter", "Time", "Id" });

        migrationBuilder.CreateIndex(
            name: "IX_EstateAuctionEvidence_EstateId",
            table: "EstateAuctionEvidence",
            column: "EstateId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // A downgrade must not silently discard holds, relisting decisions or the
        // last evidence that a dead NPC needs an identity. Check before MySQL DDL
        // commits any changes. Only the transient guard lives on this connection.
        migrationBuilder.Sql("DROP TEMPORARY TABLE IF EXISTS `RetentionDowngradeWouldLoseEvidence`");
        migrationBuilder.Sql("CREATE TEMPORARY TABLE `RetentionDowngradeWouldLoseEvidence` (`Blocked` int PRIMARY KEY)");
        migrationBuilder.Sql("INSERT INTO `RetentionDowngradeWouldLoseEvidence` VALUES (1)");
        migrationBuilder.Sql("""
            INSERT INTO `RetentionDowngradeWouldLoseEvidence`
            SELECT 1 WHERE EXISTS (SELECT 1 FROM `ServerMaintenanceTasks` WHERE `Retention` IS NOT NULL)
                OR EXISTS (SELECT 1 FROM `Characters` WHERE `HasRetainedAttribution` = 1)
                OR EXISTS (SELECT 1 FROM `EstateAuctionEvidence`)
            """);
        migrationBuilder.Sql("DROP TEMPORARY TABLE `RetentionDowngradeWouldLoseEvidence`");

        migrationBuilder.DropTable(
            name: "EstateAuctionEvidence");

        migrationBuilder.DropIndex(
            name: "IX_ShopperLogs_ShopperId_DateTime_Id",
            table: "ShopperLogs");

        migrationBuilder.DropIndex(
            name: "IX_ShopperLogs_ShopperId_LogType_DateTime_Id",
            table: "ShopperLogs");

        migrationBuilder.DropIndex(
            name: "IX_RestaurantTableSessions_History",
            table: "RestaurantTableSessions");

        migrationBuilder.DropIndex(
            name: "IX_RestaurantOrders_History",
            table: "RestaurantOrders");

        migrationBuilder.DropIndex(
            name: "IX_HospitalServiceRequests_History",
            table: "HospitalServiceRequests");

        migrationBuilder.DropIndex(
            name: "IX_EmploymentActionSteps_HospitalRequestId_StepType",
            table: "EmploymentActionSteps");

        migrationBuilder.DropIndex(
            name: "IX_CharacterLog_IsPlayerCharacter_Time_Id",
            table: "CharacterLog");

        migrationBuilder.DropColumn(
            name: "Retention",
            table: "ServerMaintenanceTasks");

        migrationBuilder.DropColumn(
            name: "HospitalRequestId",
            table: "EmploymentActionSteps");

        migrationBuilder.DropColumn(
            name: "HasRetainedAttribution",
            table: "Characters");

        migrationBuilder.DropColumn(
            name: "LegacyResultsRecordedUtc",
            table: "AuctionHouses");
    }
}
