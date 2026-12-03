using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261203004536_EconomicSearchNameIndexes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_FutureProgs_FunctionName",
            table: "FutureProgs",
            column: "FunctionName");

        migrationBuilder.CreateIndex(
            name: "IX_Clans_Alias",
            table: "Clans",
            column: "Alias");

        migrationBuilder.CreateIndex(
            name: "IX_Clans_Name",
            table: "Clans",
            column: "Name");

        migrationBuilder.CreateIndex(
            name: "IX_Characters_Name",
            table: "Characters",
            column: "Name")
            .Annotation("MySql:IndexPrefixLength", new[] { 191 });

        migrationBuilder.CreateIndex(
            name: "IX_Accounts_Name",
            table: "Accounts",
            column: "Name")
            .Annotation("MySql:IndexPrefixLength", new[] { 191 });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_FutureProgs_FunctionName",
            table: "FutureProgs");

        migrationBuilder.DropIndex(
            name: "IX_Clans_Alias",
            table: "Clans");

        migrationBuilder.DropIndex(
            name: "IX_Clans_Name",
            table: "Clans");

        migrationBuilder.DropIndex(
            name: "IX_Characters_Name",
            table: "Characters");

        migrationBuilder.DropIndex(
            name: "IX_Accounts_Name",
            table: "Accounts");
    }
}
