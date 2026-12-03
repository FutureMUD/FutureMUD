using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261203004552_ScriptedEventParticipationAndQuestionnaires : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "AudienceAttendanceMode",
            table: "ScriptedEvents",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<DateTime>(
            name: "AudienceRoomEndUtc",
            table: "ScriptedEvents",
            type: "datetime(6)",
            nullable: true);

        migrationBuilder.AddColumn<long>(
            name: "AudienceRoomId",
            table: "ScriptedEvents",
            type: "bigint",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "AudienceRoomStartUtc",
            table: "ScriptedEvents",
            type: "datetime(6)",
            nullable: true);

        migrationBuilder.AddColumn<long>(
            name: "SourceTemplateId",
            table: "ScriptedEvents",
            type: "bigint",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "ConsequenceState",
            table: "ScriptedEventMultipleChoiceQuestions",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "DisplayOrder",
            table: "ScriptedEventMultipleChoiceQuestions",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<ulong>(
            name: "EndsEvent",
            table: "ScriptedEventMultipleChoiceQuestionAnswers",
            type: "bit(1)",
            nullable: false,
            defaultValue: 0ul);

        migrationBuilder.AddColumn<long>(
            name: "NextFreeTextQuestionId",
            table: "ScriptedEventMultipleChoiceQuestionAnswers",
            type: "bigint",
            nullable: true);

        migrationBuilder.AddColumn<long>(
            name: "NextMultipleChoiceQuestionId",
            table: "ScriptedEventMultipleChoiceQuestionAnswers",
            type: "bigint",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "DisplayOrder",
            table: "ScriptedEventFreeTextQuestions",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<ulong>(
            name: "IsAnswered",
            table: "ScriptedEventFreeTextQuestions",
            type: "bit(1)",
            nullable: false,
            defaultValue: 0ul);

        migrationBuilder.CreateTable(
            name: "CharacterRoomPresenceCoverage",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false),
                TrackingFromUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CharacterRoomPresenceCoverage", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "CharacterRoomPresences",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint(20)", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                CharacterId = table.Column<long>(type: "bigint(20)", nullable: false),
                CharacterInstanceId = table.Column<long>(type: "bigint", nullable: false),
                RoomId = table.Column<long>(type: "bigint(20)", nullable: false),
                EnteredUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                ExitedUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                ExitCertain = table.Column<ulong>(type: "bit(1)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PRIMARY", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_ScriptedEvents_SourceTemplateId_CharacterId",
            table: "ScriptedEvents",
            columns: new[] { "SourceTemplateId", "CharacterId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CharacterRoomPresences_CharacterRoomEntered",
            table: "CharacterRoomPresences",
            columns: new[] { "CharacterId", "RoomId", "EnteredUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_CharacterRoomPresences_Open",
            table: "CharacterRoomPresences",
            columns: new[] { "ExitedUtc", "ExitCertain" });

        migrationBuilder.CreateIndex(
            name: "IX_CharacterRoomPresences_RoomEntered",
            table: "CharacterRoomPresences",
            columns: new[] { "RoomId", "EnteredUtc" });

        // Existing menus presented choices first, followed by free-text questions.
        migrationBuilder.Sql("""
            UPDATE ScriptedEventMultipleChoiceQuestions q
            JOIN (
                SELECT Id, ROW_NUMBER() OVER (PARTITION BY ScriptedEventId ORDER BY Id) AS Position
                FROM ScriptedEventMultipleChoiceQuestions
            ) ranked ON ranked.Id = q.Id
            SET q.DisplayOrder = ranked.Position;
            """);
        migrationBuilder.Sql("""
            UPDATE ScriptedEventFreeTextQuestions q
            JOIN (
                SELECT Id, ROW_NUMBER() OVER (PARTITION BY ScriptedEventId ORDER BY Id) AS Position
                FROM ScriptedEventFreeTextQuestions
            ) ranked ON ranked.Id = q.Id
            LEFT JOIN (
                SELECT ScriptedEventId, COUNT(*) AS ChoiceCount
                FROM ScriptedEventMultipleChoiceQuestions GROUP BY ScriptedEventId
            ) choices ON choices.ScriptedEventId = q.ScriptedEventId
            JOIN ScriptedEvents e ON e.Id = q.ScriptedEventId
            SET q.DisplayOrder = COALESCE(choices.ChoiceCount, 0) + ranked.Position,
                q.IsAnswered = (e.IsFinished OR COALESCE(CHAR_LENGTH(q.Answer), 0) > 0);
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CharacterRoomPresenceCoverage");

        migrationBuilder.DropTable(
            name: "CharacterRoomPresences");

        migrationBuilder.DropIndex(
            name: "IX_ScriptedEvents_SourceTemplateId_CharacterId",
            table: "ScriptedEvents");

        migrationBuilder.DropColumn(
            name: "AudienceAttendanceMode",
            table: "ScriptedEvents");

        migrationBuilder.DropColumn(
            name: "AudienceRoomEndUtc",
            table: "ScriptedEvents");

        migrationBuilder.DropColumn(
            name: "AudienceRoomId",
            table: "ScriptedEvents");

        migrationBuilder.DropColumn(
            name: "AudienceRoomStartUtc",
            table: "ScriptedEvents");

        migrationBuilder.DropColumn(
            name: "SourceTemplateId",
            table: "ScriptedEvents");

        migrationBuilder.DropColumn(
            name: "ConsequenceState",
            table: "ScriptedEventMultipleChoiceQuestions");

        migrationBuilder.DropColumn(
            name: "DisplayOrder",
            table: "ScriptedEventMultipleChoiceQuestions");

        migrationBuilder.DropColumn(
            name: "EndsEvent",
            table: "ScriptedEventMultipleChoiceQuestionAnswers");

        migrationBuilder.DropColumn(
            name: "NextFreeTextQuestionId",
            table: "ScriptedEventMultipleChoiceQuestionAnswers");

        migrationBuilder.DropColumn(
            name: "NextMultipleChoiceQuestionId",
            table: "ScriptedEventMultipleChoiceQuestionAnswers");

        migrationBuilder.DropColumn(
            name: "DisplayOrder",
            table: "ScriptedEventFreeTextQuestions");

        migrationBuilder.DropColumn(
            name: "IsAnswered",
            table: "ScriptedEventFreeTextQuestions");
    }
}
