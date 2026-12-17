using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261217073915_ChargenQuestionnaires : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "CharacterQuestionnaireHistories",
            columns: table => new
            {
                CharacterId = table.Column<long>(type: "bigint(20)", nullable: false),
                ApplicationId = table.Column<long>(type: "bigint", nullable: false),
                Responses = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Delivery = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CharacterQuestionnaireHistories", x => x.CharacterId);
                table.ForeignKey(
                    name: "FK_CharacterQuestionnaireHistories_Characters_CharacterId",
                    column: x => x.CharacterId,
                    principalTable: "Characters",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "ChargenQuestionnaires",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Name = table.Column<string>(type: "varchar(180)", maxLength: 180, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Definition = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Revision = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ChargenQuestionnaires", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "ChargenQuestions",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                QuestionnaireId = table.Column<long>(type: "bigint", nullable: false),
                Name = table.Column<string>(type: "varchar(180)", maxLength: 180, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Definition = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Revision = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ChargenQuestions", x => x.Id);
                table.ForeignKey(
                    name: "FK_ChargenQuestions_ChargenQuestionnaires_QuestionnaireId",
                    column: x => x.QuestionnaireId,
                    principalTable: "ChargenQuestionnaires",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "ChargenAnswers",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                QuestionId = table.Column<long>(type: "bigint", nullable: false),
                Name = table.Column<string>(type: "varchar(180)", maxLength: 180, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Definition = table.Column<string>(type: "longtext", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Revision = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ChargenAnswers", x => x.Id);
                table.ForeignKey(
                    name: "FK_ChargenAnswers_ChargenQuestions_QuestionId",
                    column: x => x.QuestionId,
                    principalTable: "ChargenQuestions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_CharacterQuestionnaireHistories_ApplicationId",
            table: "CharacterQuestionnaireHistories",
            column: "ApplicationId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ChargenAnswers_QuestionId_Name",
            table: "ChargenAnswers",
            columns: new[] { "QuestionId", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ChargenQuestionnaires_Name",
            table: "ChargenQuestionnaires",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ChargenQuestions_Name",
            table: "ChargenQuestions",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ChargenQuestions_QuestionnaireId",
            table: "ChargenQuestions",
            column: "QuestionnaireId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CharacterQuestionnaireHistories");

        migrationBuilder.DropTable(
            name: "ChargenAnswers");

        migrationBuilder.DropTable(
            name: "ChargenQuestions");

        migrationBuilder.DropTable(
            name: "ChargenQuestionnaires");
    }
}
