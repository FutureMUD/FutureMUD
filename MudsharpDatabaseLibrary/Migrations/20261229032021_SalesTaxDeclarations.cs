using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261229032021_SalesTaxDeclarations : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "SalesTaxEvidence",
            table: "ShopTransactionRecords",
            type: "text",
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "SalesTaxOffice",
            table: "EconomicZones",
            type: "longtext",
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "SalesTaxReturns",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                EconomicZoneId = table.Column<long>(type: "bigint", nullable: false),
                ShopId = table.Column<long>(type: "bigint", nullable: false),
                FinancialPeriodId = table.Column<long>(type: "bigint", nullable: false),
                CurrencyId = table.Column<long>(type: "bigint", nullable: false),
                Revision = table.Column<long>(type: "bigint", nullable: false),
                Filed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                Assessment = table.Column<decimal>(type: "decimal(58,29)", precision: 58, scale: 29, nullable: false),
                Definition = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SalesTaxReturns", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_SalesTaxReturns_EconomicZoneId_Filed",
            table: "SalesTaxReturns",
            columns: new[] { "EconomicZoneId", "Filed" });

        migrationBuilder.CreateIndex(
            name: "IX_SalesTaxReturns_EconomicZoneId_ShopId_FinancialPeriodId",
            table: "SalesTaxReturns",
            columns: new[] { "EconomicZoneId", "ShopId", "FinancialPeriodId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "SalesTaxReturns");

        migrationBuilder.DropColumn(
            name: "SalesTaxEvidence",
            table: "ShopTransactionRecords");

        migrationBuilder.DropColumn(
            name: "SalesTaxOffice",
            table: "EconomicZones");
    }
}
