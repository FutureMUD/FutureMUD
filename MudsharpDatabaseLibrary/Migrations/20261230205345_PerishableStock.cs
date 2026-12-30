using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261230205345_PerishableStock : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<long>(
            name: "StockItemId",
            table: "ShopTransactionRecords",
            type: "bigint",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "StockQuantity",
            table: "ShopTransactionRecords",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "FreshnessPolicy",
            table: "Merchandises",
            type: "text",
            nullable: true,
            collation: "utf8mb4_unicode_ci")
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "FoodAgeCheckpoints",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false),
                AgeTicks = table.Column<long>(type: "bigint", nullable: false),
                SavedUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                CalendarId = table.Column<long>(type: "bigint", nullable: true),
                GameSeconds = table.Column<long>(type: "bigint", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_FoodAgeCheckpoints", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "FoodAgeCheckpoints");

        migrationBuilder.DropColumn(
            name: "StockItemId",
            table: "ShopTransactionRecords");

        migrationBuilder.DropColumn(
            name: "StockQuantity",
            table: "ShopTransactionRecords");

        migrationBuilder.DropColumn(
            name: "FreshnessPolicy",
            table: "Merchandises");
    }
}
