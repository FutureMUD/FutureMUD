using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261201121105_EconomicSettlementRecords : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "AccountingState",
            table: "Hotels",
            type: "longtext",
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<decimal>(
            name: "NetAmount",
            table: "EmploymentPayables",
            type: "decimal(58,29)",
            nullable: true);

        migrationBuilder.AddColumn<decimal>(
            name: "TaxWithheld",
            table: "EmploymentPayables",
            type: "decimal(58,29)",
            nullable: false,
            defaultValue: 0m);

        migrationBuilder.CreateIndex(
            name: "IX_EconomicActivityRecords_Reference_Time",
            table: "EconomicActivityRecords",
            columns: new[] { "ReferenceType", "ReferenceId", "RealDateTime", "Id" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_EconomicActivityRecords_Reference_Time",
            table: "EconomicActivityRecords");

        migrationBuilder.DropColumn(
            name: "AccountingState",
            table: "Hotels");

        migrationBuilder.DropColumn(
            name: "NetAmount",
            table: "EmploymentPayables");

        migrationBuilder.DropColumn(
            name: "TaxWithheld",
            table: "EmploymentPayables");
    }
}
