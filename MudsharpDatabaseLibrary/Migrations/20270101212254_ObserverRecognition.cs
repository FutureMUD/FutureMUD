using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20270101212254_ObserverRecognition : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "RecognitionData",
            table: "Materials",
            type: "text",
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "RecognitionData",
            table: "Liquids",
            type: "text",
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "RecognitionData",
            table: "Gases",
            type: "text",
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "RecognitionData",
            table: "GameItemProtos",
            type: "text",
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "RecognitionData",
            table: "Materials");

        migrationBuilder.DropColumn(
            name: "RecognitionData",
            table: "Liquids");

        migrationBuilder.DropColumn(
            name: "RecognitionData",
            table: "Gases");

        migrationBuilder.DropColumn(
            name: "RecognitionData",
            table: "GameItemProtos");
    }
}
