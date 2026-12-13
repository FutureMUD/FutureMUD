using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261202232741_TieredEconomicHistoryRetention : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<long>(
            name: "CurrencyIdAtBooking",
            table: "BankAccountTransactions",
            type: "bigint(20)",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "RealDateTime",
            table: "BankAccountTransactions",
            type: "datetime",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "EconomicActivityDailyAggregates",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint(20)", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                BucketUtc = table.Column<DateTime>(type: "datetime", nullable: false),
                ZoneId = table.Column<long>(type: "bigint(20)", nullable: false),
                FinancialPeriodKey = table.Column<long>(type: "bigint(20)", nullable: false),
                MudCalendarKey = table.Column<long>(type: "bigint(20)", nullable: false),
                MudYearKey = table.Column<int>(type: "int(11)", nullable: false),
                MudMonthKey = table.Column<int>(type: "int(11)", nullable: false),
                MudWeekKey = table.Column<int>(type: "int(11)", nullable: false),
                MudDayKey = table.Column<int>(type: "int(11)", nullable: false),
                CurrencyId = table.Column<long>(type: "bigint(20)", nullable: false),
                ActivityType = table.Column<int>(type: "int(11)", nullable: false),
                VolumeClassification = table.Column<int>(type: "int(11)", nullable: false),
                AttributionType = table.Column<string>(type: "varchar(100)", nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                AttributionId = table.Column<long>(type: "bigint(20)", nullable: false),
                Amount = table.Column<decimal>(type: "decimal(58,29)", nullable: false),
                GlobalBaseValue = table.Column<decimal>(type: "decimal(58,29)", nullable: false),
                EventCount = table.Column<long>(type: "bigint(20)", nullable: false),
                PcIncomeAmount = table.Column<decimal>(type: "decimal(58,29)", nullable: false),
                PcIncomeGlobalBaseValue = table.Column<decimal>(type: "decimal(58,29)", nullable: false),
                PcInvolved = table.Column<bool>(type: "tinyint(1)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PRIMARY", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "EconomicActivityMonthlyAggregates",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint(20)", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                BucketUtc = table.Column<DateTime>(type: "datetime", nullable: false),
                ZoneId = table.Column<long>(type: "bigint(20)", nullable: false),
                CurrencyId = table.Column<long>(type: "bigint(20)", nullable: false),
                ActivityType = table.Column<int>(type: "int(11)", nullable: false),
                VolumeClassification = table.Column<int>(type: "int(11)", nullable: false),
                Amount = table.Column<decimal>(type: "decimal(58,29)", nullable: false),
                GlobalBaseValue = table.Column<decimal>(type: "decimal(58,29)", nullable: false),
                EventCount = table.Column<long>(type: "bigint(20)", nullable: false),
                PcIncomeAmount = table.Column<decimal>(type: "decimal(58,29)", nullable: false),
                PcIncomeGlobalBaseValue = table.Column<decimal>(type: "decimal(58,29)", nullable: false),
                PcInvolved = table.Column<bool>(type: "tinyint(1)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PRIMARY", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "EconomicStatementRetentionSummaries",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint(20)", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                SourceType = table.Column<int>(type: "int(11)", nullable: false),
                OwnerType = table.Column<string>(type: "varchar(100)", nullable: false, collation: "utf8_general_ci")
                    .Annotation("MySql:CharSet", "utf8"),
                OwnerId = table.Column<long>(type: "bigint(20)", nullable: false),
                CurrencyId = table.Column<long>(type: "bigint(20)", nullable: false),
                PeriodType = table.Column<int>(type: "int(11)", nullable: false),
                PeriodStartUtc = table.Column<DateTime>(type: "datetime", nullable: false),
                CategoryKey = table.Column<string>(type: "varchar(100)", nullable: false, collation: "utf8_general_ci")
                    .Annotation("MySql:CharSet", "utf8"),
                TransactionCount = table.Column<long>(type: "bigint(20)", nullable: false),
                OpeningEventId = table.Column<long>(type: "bigint(20)", nullable: false),
                ClosingEventId = table.Column<long>(type: "bigint(20)", nullable: false),
                OpeningBalance = table.Column<decimal>(type: "decimal(58,29)", nullable: false),
                Credits = table.Column<decimal>(type: "decimal(58,29)", nullable: false),
                Debits = table.Column<decimal>(type: "decimal(58,29)", nullable: false),
                Tax = table.Column<decimal>(type: "decimal(58,29)", nullable: false),
                ClosingBalance = table.Column<decimal>(type: "decimal(58,29)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PRIMARY", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "EconomyRetentionRuns",
            columns: table => new
            {
                QueueId = table.Column<int>(type: "int", nullable: false),
                LastSuccessUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                FoundWork = table.Column<bool>(type: "tinyint(1)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EconomyRetentionRuns", x => x.QueueId);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "EconomySnapshotRetentionSamples",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint(20)", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Tier = table.Column<int>(type: "int(11)", nullable: false),
                BucketStartUtc = table.Column<DateTime>(type: "datetime", nullable: false),
                EconomicZoneId = table.Column<long>(type: "bigint(20)", nullable: false),
                CurrencyId = table.Column<long>(type: "bigint(20)", nullable: false),
                Metric = table.Column<int>(type: "int(11)", nullable: false),
                LowGlobalBaseValue = table.Column<decimal>(type: "decimal(58,29)", nullable: false),
                LowObservedAtUtc = table.Column<DateTime>(type: "datetime", nullable: false),
                LowSnapshotId = table.Column<long>(type: "bigint(20)", nullable: false),
                HighGlobalBaseValue = table.Column<decimal>(type: "decimal(58,29)", nullable: false),
                HighObservedAtUtc = table.Column<DateTime>(type: "datetime", nullable: false),
                HighSnapshotId = table.Column<long>(type: "bigint(20)", nullable: false),
                ClosingGlobalBaseValue = table.Column<decimal>(type: "decimal(58,29)", nullable: false),
                ClosingObservedAtUtc = table.Column<DateTime>(type: "datetime", nullable: false),
                ClosingSnapshotId = table.Column<long>(type: "bigint(20)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PRIMARY", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.InsertData(
            table: "EconomyRetentionRuns",
            columns: new[] { "QueueId", "FoundWork", "LastSuccessUtc" },
            values: new object[,]
            {
                { 1, false, null },
                { 2, false, null },
                { 3, false, null },
                { 4, false, null },
                { 5, false, null }
            });

        migrationBuilder.CreateIndex(
            name: "IX_VirtualCashLedgerEntries_RealDateTime_Id",
            table: "VirtualCashLedgerEntries",
            columns: new[] { "RealDateTime", "Id" });

        migrationBuilder.CreateIndex(
            name: "IX_ShopTransactionRecords_RealDateTime_Id",
            table: "ShopTransactionRecords",
            columns: new[] { "RealDateTime", "Id" });

        migrationBuilder.CreateIndex(
            name: "IX_BankAccountTransactions_RealDateTime_Id",
            table: "BankAccountTransactions",
            columns: new[] { "RealDateTime", "Id" });

        migrationBuilder.CreateIndex(
            name: "IX_EconomicActivityDaily_Attribution_Date",
            table: "EconomicActivityDailyAggregates",
            columns: new[] { "AttributionType", "AttributionId", "BucketUtc" });

        migrationBuilder.CreateIndex(
            name: "UX_EconomicActivityDailyAggregates_Dimension",
            table: "EconomicActivityDailyAggregates",
            columns: new[] { "BucketUtc", "ZoneId", "FinancialPeriodKey", "MudCalendarKey", "MudYearKey", "MudMonthKey", "MudWeekKey", "MudDayKey", "CurrencyId", "ActivityType", "VolumeClassification", "AttributionType", "AttributionId", "PcInvolved" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_EconomicActivityMonthlyAggregates_Bucket_Zone",
            table: "EconomicActivityMonthlyAggregates",
            columns: new[] { "BucketUtc", "ZoneId" });

        migrationBuilder.CreateIndex(
            name: "UX_EconomicActivityMonthlyAggregates_Dimension",
            table: "EconomicActivityMonthlyAggregates",
            columns: new[] { "BucketUtc", "ZoneId", "CurrencyId", "ActivityType", "VolumeClassification", "PcInvolved" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_EconomicStatementRetention_Tier_Date",
            table: "EconomicStatementRetentionSummaries",
            columns: new[] { "SourceType", "PeriodType", "PeriodStartUtc", "Id" });

        migrationBuilder.CreateIndex(
            name: "UX_EconomicStatementRetentionSummaries_PeriodCategory",
            table: "EconomicStatementRetentionSummaries",
            columns: new[] { "SourceType", "OwnerType", "OwnerId", "CurrencyId", "PeriodType", "PeriodStartUtc", "CategoryKey" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_RetainedSnapshots_Series_Closing",
            table: "EconomySnapshotRetentionSamples",
            columns: new[] { "EconomicZoneId", "CurrencyId", "Metric", "ClosingObservedAtUtc", "ClosingSnapshotId" });

        migrationBuilder.CreateIndex(
            name: "UX_EconomySnapshotRetentionSamples_Series",
            table: "EconomySnapshotRetentionSamples",
            columns: new[] { "Tier", "BucketStartUtc", "EconomicZoneId", "CurrencyId", "Metric" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "EconomicActivityDailyAggregates");

        migrationBuilder.DropTable(
            name: "EconomicActivityMonthlyAggregates");

        migrationBuilder.DropTable(
            name: "EconomicStatementRetentionSummaries");

        migrationBuilder.DropTable(
            name: "EconomyRetentionRuns");

        migrationBuilder.DropTable(
            name: "EconomySnapshotRetentionSamples");

        migrationBuilder.DropIndex(
            name: "IX_VirtualCashLedgerEntries_RealDateTime_Id",
            table: "VirtualCashLedgerEntries");

        migrationBuilder.DropIndex(
            name: "IX_ShopTransactionRecords_RealDateTime_Id",
            table: "ShopTransactionRecords");

        migrationBuilder.DropIndex(
            name: "IX_BankAccountTransactions_RealDateTime_Id",
            table: "BankAccountTransactions");

        migrationBuilder.DropColumn(
            name: "CurrencyIdAtBooking",
            table: "BankAccountTransactions");

        migrationBuilder.DropColumn(
            name: "RealDateTime",
            table: "BankAccountTransactions");
    }
}
