using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261203025645_AddAnatomyChangePackages : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AnatomyChangePackages",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                OwnerAccountId = table.Column<long>(type: "bigint", nullable: false),
                Status = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Version = table.Column<long>(type: "bigint", nullable: false),
                Edits = table.Column<string>(type: "mediumtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Baselines = table.Column<string>(type: "mediumtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Policy = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                ReviewerAccountId = table.Column<long>(type: "bigint", nullable: true),
                QueuedByAccountId = table.Column<long>(type: "bigint", nullable: true),
                UpdatedUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                Report = table.Column<string>(type: "mediumtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AnatomyChangePackages", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "AnatomyPackageSelections",
            columns: table => new
            {
                AccountId = table.Column<long>(type: "bigint(20)", nullable: false),
                PackageId = table.Column<long>(type: "bigint", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AnatomyPackageSelections", x => x.AccountId);
                table.ForeignKey(
                    name: "FK_AnatomyPackageSelections_Accounts_AccountId",
                    column: x => x.AccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AnatomyPackageSelections_AnatomyChangePackages_PackageId",
                    column: x => x.PackageId,
                    principalTable: "AnatomyChangePackages",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_AnatomyChangePackages_OwnerAccountId_Status",
            table: "AnatomyChangePackages",
            columns: new[] { "OwnerAccountId", "Status" });

        migrationBuilder.CreateIndex(
            name: "IX_AnatomyChangePackages_Status_Id",
            table: "AnatomyChangePackages",
            columns: new[] { "Status", "Id" });

        migrationBuilder.CreateIndex(
            name: "IX_AnatomyPackageSelections_PackageId",
            table: "AnatomyPackageSelections",
            column: "PackageId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AnatomyPackageSelections");

        migrationBuilder.DropTable(
            name: "AnatomyChangePackages");
    }
}
