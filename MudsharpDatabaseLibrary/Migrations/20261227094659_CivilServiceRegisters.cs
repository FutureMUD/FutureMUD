using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261227094659_CivilServiceRegisters : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "CivilServiceRecords",
            columns: table => new
            {
                EconomicZoneId = table.Column<long>(type: "bigint(20)", nullable: false),
                Kind = table.Column<string>(type: "varchar(64)", nullable: false, collation: "utf8mb4_bin")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                RecordKey = table.Column<string>(type: "varchar(96)", nullable: false, collation: "utf8mb4_bin")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Definition = table.Column<string>(type: "longtext", nullable: false, collation: "utf8mb4_bin")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Revision = table.Column<long>(type: "bigint(20)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PRIMARY", x => new { x.EconomicZoneId, x.Kind, x.RecordKey });
                table.ForeignKey(
                    name: "FK_CivilServiceRecords_EconomicZones",
                    column: x => x.EconomicZoneId,
                    principalTable: "EconomicZones",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CivilServiceRecords");
    }
}
