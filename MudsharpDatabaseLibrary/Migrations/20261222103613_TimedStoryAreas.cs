using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261222103613_TimedStoryAreas : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "BallotClosesUtc",
            table: "ScriptedEvents",
            type: "datetime(6)",
            nullable: true);

        migrationBuilder.AddColumn<long>(
            name: "StoryArcId",
            table: "ScriptedEvents",
            type: "bigint",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "VotedUtc",
            table: "ScriptedEventMultipleChoiceQuestions",
            type: "datetime(6)",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "BallotOption",
            table: "ScriptedEventMultipleChoiceQuestionAnswers",
            type: "varchar(64)",
            maxLength: 64,
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "StoryAreas",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Name = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Enabled = table.Column<ulong>(type: "bit(1)", nullable: false),
                PauseReason = table.Column<string>(type: "text", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StoryAreas", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "StoryArcs",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                StoryAreaId = table.Column<long>(type: "bigint", nullable: false),
                Definition = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Phase = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                OpenedUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                ClosesUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                StartedUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                EndsUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                FinishedUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                Tally = table.Column<string>(type: "text", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Winner = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Outcome = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                NextStep = table.Column<int>(type: "int", nullable: false),
                RecoveryLog = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_StoryArcs", x => x.Id);
                table.ForeignKey(
                    name: "FK_StoryArcs_StoryAreas_StoryAreaId",
                    column: x => x.StoryAreaId,
                    principalTable: "StoryAreas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_ScriptedEvents_StoryArcId_CharacterId",
            table: "ScriptedEvents",
            columns: new[] { "StoryArcId", "CharacterId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_StoryArcs_StoryAreaId_Phase",
            table: "StoryArcs",
            columns: new[] { "StoryAreaId", "Phase" });

        migrationBuilder.CreateIndex(
            name: "IX_StoryAreas_Name",
            table: "StoryAreas",
            column: "Name",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_ScriptedEvents_StoryArcs_StoryArcId",
            table: "ScriptedEvents",
            column: "StoryArcId",
            principalTable: "StoryArcs",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ScriptedEvents_StoryArcs_StoryArcId",
            table: "ScriptedEvents");

        migrationBuilder.DropTable(
            name: "StoryArcs");

        migrationBuilder.DropTable(
            name: "StoryAreas");

        migrationBuilder.DropIndex(
            name: "IX_ScriptedEvents_StoryArcId_CharacterId",
            table: "ScriptedEvents");

        migrationBuilder.DropColumn(
            name: "BallotClosesUtc",
            table: "ScriptedEvents");

        migrationBuilder.DropColumn(
            name: "StoryArcId",
            table: "ScriptedEvents");

        migrationBuilder.DropColumn(
            name: "VotedUtc",
            table: "ScriptedEventMultipleChoiceQuestions");

        migrationBuilder.DropColumn(
            name: "BallotOption",
            table: "ScriptedEventMultipleChoiceQuestionAnswers");
    }
}
