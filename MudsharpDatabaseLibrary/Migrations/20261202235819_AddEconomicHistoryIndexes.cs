using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261202235819_AddEconomicHistoryIndexes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<long>(
            name: "OwnerIdAtBooking",
            table: "BankAccountTransactions",
            type: "bigint(20)",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "OwnerTypeAtBooking",
            table: "BankAccountTransactions",
            type: "varchar(100)",
            nullable: true,
            collation: "utf8_general_ci")
            .Annotation("MySql:CharSet", "utf8");

        migrationBuilder.CreateIndex(
            name: "IX_VirtualCashLedgerEntries_Actor",
            table: "VirtualCashLedgerEntries",
            column: "ActorId");

        migrationBuilder.CreateIndex(
            name: "IX_VirtualCashLedgerEntries_Counterparty_Time",
            table: "VirtualCashLedgerEntries",
            columns: new[] { "CounterpartyType", "CounterpartyId", "RealDateTime", "Id" });

        migrationBuilder.CreateIndex(
            name: "IX_VirtualCashLedgerEntries_Reference_Time",
            table: "VirtualCashLedgerEntries",
            columns: new[] { "ReferenceType", "ReferenceId", "RealDateTime", "Id" });

        migrationBuilder.CreateIndex(
            name: "IX_ShopTransactionRecords_ThirdParty_Time",
            table: "ShopTransactionRecords",
            columns: new[] { "ThirdPartyId", "RealDateTime", "Id" });

        migrationBuilder.CreateIndex(
            name: "IX_EconomicActivityRecords_Destination_Time",
            table: "EconomicActivityRecords",
            columns: new[] { "DestinationType", "DestinationId", "RealDateTime", "Id" });

        migrationBuilder.CreateIndex(
            name: "IX_EconomicActivityRecords_Source_Time",
            table: "EconomicActivityRecords",
            columns: new[] { "SourceType", "SourceId", "RealDateTime", "Id" });

        migrationBuilder.CreateIndex(
            name: "IX_BankAccountTransactions_OwnerAtBooking_Time",
            table: "BankAccountTransactions",
            columns: new[] { "OwnerTypeAtBooking", "OwnerIdAtBooking", "RealDateTime", "Id" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_VirtualCashLedgerEntries_Actor",
            table: "VirtualCashLedgerEntries");

        migrationBuilder.DropIndex(
            name: "IX_VirtualCashLedgerEntries_Counterparty_Time",
            table: "VirtualCashLedgerEntries");

        migrationBuilder.DropIndex(
            name: "IX_VirtualCashLedgerEntries_Reference_Time",
            table: "VirtualCashLedgerEntries");

        migrationBuilder.DropIndex(
            name: "IX_ShopTransactionRecords_ThirdParty_Time",
            table: "ShopTransactionRecords");

        migrationBuilder.DropIndex(
            name: "IX_EconomicActivityRecords_Destination_Time",
            table: "EconomicActivityRecords");

        migrationBuilder.DropIndex(
            name: "IX_EconomicActivityRecords_Source_Time",
            table: "EconomicActivityRecords");

        migrationBuilder.DropIndex(
            name: "IX_BankAccountTransactions_OwnerAtBooking_Time",
            table: "BankAccountTransactions");

        migrationBuilder.DropColumn(
            name: "OwnerIdAtBooking",
            table: "BankAccountTransactions");

        migrationBuilder.DropColumn(
            name: "OwnerTypeAtBooking",
            table: "BankAccountTransactions");
    }
}
