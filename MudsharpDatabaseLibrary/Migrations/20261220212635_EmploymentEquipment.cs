using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261220212635_EmploymentEquipment : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "EmploymentEquipmentRequirements",
            columns: table => new
            {
                EmploymentHostStateId = table.Column<long>(type: "bigint(20)", nullable: false),
                RuleKey = table.Column<string>(type: "varchar(64)", nullable: false, collation: "utf8_general_ci")
                    .Annotation("MySql:CharSet", "utf8"),
                ConfigurationJson = table.Column<string>(type: "longtext", nullable: false, collation: "utf8_general_ci")
                    .Annotation("MySql:CharSet", "utf8")
            },
            constraints: table =>
            {
                table.PrimaryKey("PRIMARY", x => new { x.EmploymentHostStateId, x.RuleKey });
                table.ForeignKey(
                    name: "FK_EmploymentEquipmentRequirements_Host",
                    column: x => x.EmploymentHostStateId,
                    principalTable: "EmploymentHostStates",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "EmploymentEquipmentItems",
            columns: table => new
            {
                GameItemId = table.Column<long>(type: "bigint(20)", nullable: false),
                EmploymentHostStateId = table.Column<long>(type: "bigint(20)", nullable: false),
                RuleKey = table.Column<string>(type: "varchar(64)", nullable: false, collation: "utf8_general_ci")
                    .Annotation("MySql:CharSet", "utf8"),
                InspectionJson = table.Column<string>(type: "longtext", nullable: false, collation: "utf8_general_ci")
                    .Annotation("MySql:CharSet", "utf8")
            },
            constraints: table =>
            {
                table.PrimaryKey("PRIMARY", x => x.GameItemId);
                table.ForeignKey(
                    name: "FK_EmploymentEquipmentItems_Requirement",
                    columns: x => new { x.EmploymentHostStateId, x.RuleKey },
                    principalTable: "EmploymentEquipmentRequirements",
                    principalColumns: new[] { "EmploymentHostStateId", "RuleKey" },
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_EmploymentEquipmentItems_Requirement",
            table: "EmploymentEquipmentItems",
            columns: new[] { "EmploymentHostStateId", "RuleKey" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "EmploymentEquipmentItems");

        migrationBuilder.DropTable(
            name: "EmploymentEquipmentRequirements");
    }
}
