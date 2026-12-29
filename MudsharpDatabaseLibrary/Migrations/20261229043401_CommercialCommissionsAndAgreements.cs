using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261229043401_CommercialCommissionsAndAgreements : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "CommercialContracts",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Reference = table.Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                    .Annotation("MySql:CharSet", "ascii"),
                PrincipalType = table.Column<int>(type: "int", nullable: false),
                PrincipalId = table.Column<long>(type: "bigint", nullable: false),
                AgentId = table.Column<long>(type: "bigint", nullable: true),
                AgreementId = table.Column<long>(type: "bigint", nullable: true),
                AdvanceId = table.Column<long>(type: "bigint", nullable: true),
                Standing = table.Column<bool>(type: "tinyint(1)", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                Closed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                Revision = table.Column<long>(type: "bigint", nullable: false),
                Definition = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommercialContracts", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "CommercialRelationships",
            columns: table => new
            {
                PrincipalType = table.Column<int>(type: "int", nullable: false),
                PrincipalId = table.Column<long>(type: "bigint", nullable: false),
                CharacterId = table.Column<long>(type: "bigint", nullable: false),
                CurrencyId = table.Column<long>(type: "bigint", nullable: false),
                Revision = table.Column<long>(type: "bigint", nullable: false),
                Definition = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommercialRelationships", x => new { x.PrincipalType, x.PrincipalId, x.CharacterId, x.CurrencyId });
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "CommercialCargo",
            columns: table => new
            {
                ItemId = table.Column<long>(type: "bigint", nullable: false),
                ContractId = table.Column<long>(type: "bigint", nullable: false),
                Quantity = table.Column<double>(type: "double", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommercialCargo", x => x.ItemId);
                table.ForeignKey(
                    name: "FK_CommercialCargo_CommercialContracts_ContractId",
                    column: x => x.ContractId,
                    principalTable: "CommercialContracts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "CommercialJournal",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ContractId = table.Column<long>(type: "bigint", nullable: false),
                Revision = table.Column<long>(type: "bigint", nullable: false),
                CommitKey = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                    .Annotation("MySql:CharSet", "ascii"),
                ActorId = table.Column<long>(type: "bigint", nullable: false),
                GameSeconds = table.Column<long>(type: "bigint", nullable: false),
                Event = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                    .Annotation("MySql:CharSet", "ascii"),
                Detail = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Balance = table.Column<decimal>(type: "decimal(58,29)", precision: 58, scale: 29, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommercialJournal", x => x.Id);
                table.ForeignKey(
                    name: "FK_CommercialJournal_CommercialContracts_ContractId",
                    column: x => x.ContractId,
                    principalTable: "CommercialContracts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "CommercialReceipts",
            columns: table => new
            {
                SaleId = table.Column<long>(type: "bigint", nullable: false),
                ContractId = table.Column<long>(type: "bigint", nullable: false),
                SupplierId = table.Column<long>(type: "bigint", nullable: false),
                CharacterId = table.Column<long>(type: "bigint", nullable: false),
                CurrencyId = table.Column<long>(type: "bigint", nullable: false),
                Total = table.Column<decimal>(type: "decimal(58,29)", precision: 58, scale: 29, nullable: false),
                Items = table.Column<string>(type: "text", nullable: false)
                    .Annotation("MySql:CharSet", "ascii")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CommercialReceipts", x => x.SaleId);
                table.ForeignKey(
                    name: "FK_CommercialReceipts_CommercialContracts_ContractId",
                    column: x => x.ContractId,
                    principalTable: "CommercialContracts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_CommercialCargo_ContractId",
            table: "CommercialCargo",
            column: "ContractId");

        migrationBuilder.CreateIndex(
            name: "IX_CommercialContracts_AdvanceId",
            table: "CommercialContracts",
            column: "AdvanceId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CommercialContracts_AgentId_Closed",
            table: "CommercialContracts",
            columns: new[] { "AgentId", "Closed" });

        migrationBuilder.CreateIndex(
            name: "IX_CommercialContracts_AgreementId",
            table: "CommercialContracts",
            column: "AgreementId");

        migrationBuilder.CreateIndex(
            name: "IX_CommercialContracts_Closed_Standing",
            table: "CommercialContracts",
            columns: new[] { "Closed", "Standing" });

        migrationBuilder.CreateIndex(
            name: "IX_CommercialContracts_PrincipalType_PrincipalId_Closed",
            table: "CommercialContracts",
            columns: new[] { "PrincipalType", "PrincipalId", "Closed" });

        migrationBuilder.CreateIndex(
            name: "IX_CommercialContracts_Reference",
            table: "CommercialContracts",
            column: "Reference",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CommercialJournal_CommitKey",
            table: "CommercialJournal",
            column: "CommitKey",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CommercialJournal_ContractId_Revision",
            table: "CommercialJournal",
            columns: new[] { "ContractId", "Revision" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CommercialReceipts_ContractId",
            table: "CommercialReceipts",
            column: "ContractId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CommercialCargo");

        migrationBuilder.DropTable(
            name: "CommercialJournal");

        migrationBuilder.DropTable(
            name: "CommercialReceipts");

        migrationBuilder.DropTable(
            name: "CommercialRelationships");

        migrationBuilder.DropTable(
            name: "CommercialContracts");
    }
}
