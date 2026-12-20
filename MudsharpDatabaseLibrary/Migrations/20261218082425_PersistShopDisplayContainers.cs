using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261218082425_PersistShopDisplayContainers : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ShopDisplayContainers",
            columns: table => new
            {
                ShopId = table.Column<long>(type: "bigint(20)", nullable: false),
                GameItemId = table.Column<long>(type: "bigint(20)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PRIMARY", x => new { x.ShopId, x.GameItemId });
                table.ForeignKey(
                    name: "FK_ShopDisplayContainers_GameItems",
                    column: x => x.GameItemId,
                    principalTable: "GameItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ShopDisplayContainers_Shops",
                    column: x => x.ShopId,
                    principalTable: "Shops",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_ShopDisplayContainers_GameItemId",
            table: "ShopDisplayContainers",
            column: "GameItemId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ShopDisplayContainers");
    }
}
