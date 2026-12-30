using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261226132512_PreserveSeveredItemInfections : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<long>(
            name: "SeveredItemId",
            table: "Infections",
            type: "bigint(20)",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "FK_Infections_SeveredItems_idx",
            table: "Infections",
            column: "SeveredItemId");

        migrationBuilder.AddForeignKey(
            name: "FK_Infections_SeveredItems",
            table: "Infections",
            column: "SeveredItemId",
            principalTable: "GameItems",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Infections_SeveredItems",
            table: "Infections");

        migrationBuilder.DropIndex(
            name: "FK_Infections_SeveredItems_idx",
            table: "Infections");

        migrationBuilder.DropColumn(
            name: "SeveredItemId",
            table: "Infections");
    }
}
