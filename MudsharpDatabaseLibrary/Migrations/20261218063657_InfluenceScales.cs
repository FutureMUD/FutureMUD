using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261218063657_InfluenceScales : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "InfluenceScales",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, collation: "utf8mb4_unicode_ci")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Revision = table.Column<long>(type: "bigint", nullable: false),
                Enabled = table.Column<bool>(type: "tinyint(1)", nullable: false),
                AllowHarm = table.Column<bool>(type: "tinyint(1)", nullable: false),
                Definition = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InfluenceScales", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "CharacterInfluences",
            columns: table => new
            {
                ScaleId = table.Column<long>(type: "bigint", nullable: false),
                CharacterId = table.Column<long>(type: "bigint(20)", nullable: false),
                Revision = table.Column<long>(type: "bigint", nullable: false),
                State = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CharacterInfluences", x => new { x.ScaleId, x.CharacterId });
                table.ForeignKey(
                    name: "FK_CharacterInfluences_Characters_CharacterId",
                    column: x => x.CharacterId,
                    principalTable: "Characters",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CharacterInfluences_InfluenceScales_ScaleId",
                    column: x => x.ScaleId,
                    principalTable: "InfluenceScales",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "InfluenceReceipts",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ScaleId = table.Column<long>(type: "bigint", nullable: false),
                DefinitionRevision = table.Column<long>(type: "bigint", nullable: false),
                RecordedUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                CharacterId = table.Column<long>(type: "bigint", nullable: true),
                RoomId = table.Column<long>(type: "bigint", nullable: true),
                ActorId = table.Column<long>(type: "bigint", nullable: true),
                Operation = table.Column<string>(type: "varchar(190)", maxLength: 190, nullable: false, collation: "utf8mb4_bin")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Incident = table.Column<string>(type: "varchar(160)", maxLength: 160, nullable: true, collation: "utf8mb4_bin")
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Kind = table.Column<string>(type: "varchar(48)", maxLength: 48, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Details = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InfluenceReceipts", x => x.Id);
                table.ForeignKey(
                    name: "FK_InfluenceReceipts_InfluenceScales_ScaleId",
                    column: x => x.ScaleId,
                    principalTable: "InfluenceScales",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "RoomInfluences",
            columns: table => new
            {
                ScaleId = table.Column<long>(type: "bigint", nullable: false),
                RoomId = table.Column<long>(type: "bigint(20)", nullable: false),
                Revision = table.Column<long>(type: "bigint", nullable: false),
                State = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RoomInfluences", x => new { x.ScaleId, x.RoomId });
                table.ForeignKey(
                    name: "FK_RoomInfluences_InfluenceScales_ScaleId",
                    column: x => x.ScaleId,
                    principalTable: "InfluenceScales",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_RoomInfluences_Rooms_RoomId",
                    column: x => x.RoomId,
                    principalTable: "Rooms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_CharacterInfluences_CharacterId",
            table: "CharacterInfluences",
            column: "CharacterId");

        migrationBuilder.CreateIndex(
            name: "IX_InfluenceReceipts_ScaleId_CharacterId_Incident_Id",
            table: "InfluenceReceipts",
            columns: new[] { "ScaleId", "CharacterId", "Incident", "Id" });

        migrationBuilder.CreateIndex(
            name: "IX_InfluenceReceipts_ScaleId_Operation",
            table: "InfluenceReceipts",
            columns: new[] { "ScaleId", "Operation" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_InfluenceReceipts_ScaleId_RoomId_Id",
            table: "InfluenceReceipts",
            columns: new[] { "ScaleId", "RoomId", "Id" });

        migrationBuilder.CreateIndex(
            name: "IX_InfluenceScales_Name",
            table: "InfluenceScales",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_RoomInfluences_RoomId",
            table: "RoomInfluences",
            column: "RoomId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CharacterInfluences");

        migrationBuilder.DropTable(
            name: "InfluenceReceipts");

        migrationBuilder.DropTable(
            name: "RoomInfluences");

        migrationBuilder.DropTable(
            name: "InfluenceScales");
    }
}
