using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261228221431_AddCommercialAdvances : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "CommercialAdvancePolicies",
            columns: table => new
            {
                ShopId = table.Column<long>(type: "bigint", nullable: false),
                CurrencyId = table.Column<long>(type: "bigint", nullable: false),
                Standing = table.Column<bool>(type: "tinyint(1)", nullable: false),
                Limit = table.Column<decimal>(type: "decimal(58,29)", precision: 58, scale: 29, nullable: false),
                AuditTraitId = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommercialAdvancePolicies", x => x.ShopId);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "CommercialAdvances",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ShopId = table.Column<long>(type: "bigint", nullable: false),
                EmployeeId = table.Column<long>(type: "bigint", nullable: false),
                CurrencyId = table.Column<long>(type: "bigint", nullable: false),
                AuditTraitId = table.Column<long>(type: "bigint", nullable: false),
                Closed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                Revision = table.Column<long>(type: "bigint", nullable: false),
                Definition = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommercialAdvances", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "CommercialCounterfoils",
            columns: table => new
            {
                SaleId = table.Column<long>(type: "bigint", nullable: false),
                AdvanceId = table.Column<long>(type: "bigint", nullable: false),
                SupplierId = table.Column<long>(type: "bigint", nullable: false),
                Amount = table.Column<decimal>(type: "decimal(58,29)", precision: 58, scale: 29, nullable: false),
                Description = table.Column<string>(type: "text", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommercialCounterfoils", x => x.SaleId);
                table.ForeignKey(
                    name: "FK_CommercialCounterfoils_CommercialAdvances_AdvanceId",
                    column: x => x.AdvanceId,
                    principalTable: "CommercialAdvances",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_CommercialAdvances_EmployeeId_Closed",
            table: "CommercialAdvances",
            columns: new[] { "EmployeeId", "Closed" });

        migrationBuilder.CreateIndex(
            name: "IX_CommercialAdvances_ShopId_Closed",
            table: "CommercialAdvances",
            columns: new[] { "ShopId", "Closed" });

        migrationBuilder.CreateIndex(
            name: "IX_CommercialCounterfoils_AdvanceId",
            table: "CommercialCounterfoils",
            column: "AdvanceId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CommercialAdvancePolicies");

        migrationBuilder.DropTable(
            name: "CommercialCounterfoils");

        migrationBuilder.DropTable(
            name: "CommercialAdvances");
    }
}
