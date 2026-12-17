using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261217083408_ChargenQuestionnaireTextCapacity : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Definition",
            table: "Chargens",
            type: "longtext",
            nullable: false,
            collation: "utf8mb4_general_ci",
            oldClrType: typeof(string),
            oldType: "text",
            oldCollation: "utf8_general_ci")
            .Annotation("MySql:CharSet", "utf8mb4")
            .OldAnnotation("MySql:CharSet", "utf8");

        migrationBuilder.AlterColumn<string>(
            name: "Text",
            table: "AccountNotes",
            type: "longtext",
            nullable: false,
            collation: "utf8mb4_general_ci",
            oldClrType: typeof(string),
            oldType: "text",
            oldCollation: "utf8_general_ci")
            .Annotation("MySql:CharSet", "utf8mb4")
            .OldAnnotation("MySql:CharSet", "utf8");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "Definition",
            table: "Chargens",
            type: "text",
            nullable: false,
            collation: "utf8_general_ci",
            oldClrType: typeof(string),
            oldType: "longtext",
            oldCollation: "utf8mb4_general_ci")
            .Annotation("MySql:CharSet", "utf8")
            .OldAnnotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AlterColumn<string>(
            name: "Text",
            table: "AccountNotes",
            type: "text",
            nullable: false,
            collation: "utf8_general_ci",
            oldClrType: typeof(string),
            oldType: "longtext",
            oldCollation: "utf8mb4_general_ci")
            .Annotation("MySql:CharSet", "utf8")
            .OldAnnotation("MySql:CharSet", "utf8mb4");
    }
}
