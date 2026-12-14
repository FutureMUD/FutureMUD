using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261119110210_AIControlledNpcTeachers : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "NpcAgentActivations",
            columns: table => new
            {
                ArtificialIntelligenceId = table.Column<long>(type: "bigint(20)", nullable: false),
                IsEnabled = table.Column<bool>(type: "tinyint(1)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_NpcAgentActivations", x => x.ArtificialIntelligenceId);
                table.ForeignKey(
                    name: "FK_NpcAgentActivations_AI",
                    column: x => x.ArtificialIntelligenceId,
                    principalTable: "ArtificialIntelligences",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "NpcAgentDocumentGrants",
            columns: table => new
            {
                DocumentId = table.Column<long>(type: "bigint(20)", nullable: false),
                ArtificialIntelligenceId = table.Column<long>(type: "bigint(20)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_NpcAgentDocumentGrants", x => new { x.DocumentId, x.ArtificialIntelligenceId });
                table.ForeignKey(
                    name: "FK_NpcAgentDocumentGrants_AI",
                    column: x => x.ArtificialIntelligenceId,
                    principalTable: "ArtificialIntelligences",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_NpcAgentDocumentGrants_Documents",
                    column: x => x.DocumentId,
                    principalTable: "AIStorytellerReferenceDocuments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "NpcAgentMemories",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ArtificialIntelligenceId = table.Column<long>(type: "bigint(20)", nullable: false),
                NpcCharacterId = table.Column<long>(type: "bigint(20)", nullable: false),
                StoreKind = table.Column<int>(type: "int", nullable: false),
                SubjectType = table.Column<string>(type: "varchar(48)", maxLength: 48, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                SubjectId = table.Column<long>(type: "bigint(20)", nullable: true),
                NoteKey = table.Column<string>(type: "varchar(96)", maxLength: 96, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Title = table.Column<string>(type: "varchar(512)", maxLength: 512, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Text = table.Column<string>(type: "varchar(4096)", maxLength: 4096, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                SourceMetadata = table.Column<string>(type: "varchar(4096)", maxLength: 4096, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                CreatedOn = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                UpdatedOn = table.Column<DateTime>(type: "datetime(6)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_NpcAgentMemories", x => x.Id);
                table.ForeignKey(
                    name: "FK_NpcAgentMemories_AI",
                    column: x => x.ArtificialIntelligenceId,
                    principalTable: "ArtificialIntelligences",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_NpcAgentMemories_CharacterInstances",
                    column: x => x.NpcCharacterId,
                    principalTable: "CharacterInstances",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "NpcAgentRequestReservations",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ArtificialIntelligenceId = table.Column<long>(type: "bigint(20)", nullable: false),
                NpcCharacterId = table.Column<long>(type: "bigint(20)", nullable: false),
                IsAttentionRequest = table.Column<bool>(type: "tinyint(1)", nullable: false),
                HourWindowUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                DayWindowUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                ReservedInputTokens = table.Column<long>(type: "bigint", nullable: false),
                ReservedOutputTokens = table.Column<long>(type: "bigint", nullable: false),
                ActualInputTokens = table.Column<long>(type: "bigint", nullable: true),
                ActualOutputTokens = table.Column<long>(type: "bigint", nullable: true),
                IsInFlight = table.Column<bool>(type: "tinyint(1)", nullable: false),
                WasSubmitted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                IsSettled = table.Column<bool>(type: "tinyint(1)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_NpcAgentRequestReservations", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "NpcAgentWorldPolicies",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false),
                IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                Model = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                ReasoningEffort = table.Column<string>(type: "varchar(16)", maxLength: 16, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                StandardModel = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                FeaturedModel = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                StandardReasoningEffort = table.Column<string>(type: "varchar(16)", maxLength: 16, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                FeaturedReasoningEffort = table.Column<string>(type: "varchar(16)", maxLength: 16, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                WorldDailyTokenLimit = table.Column<long>(type: "bigint", nullable: false),
                MaxConcurrentRequests = table.Column<int>(type: "int", nullable: false),
                AttentionModel = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                AttentionReasoningEffort = table.Column<string>(type: "varchar(16)", maxLength: 16, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                AttentionMaxInputTokens = table.Column<int>(type: "int", nullable: false),
                AttentionMaxOutputTokens = table.Column<int>(type: "int", nullable: false),
                StandardMaxInputTokens = table.Column<int>(type: "int", nullable: false),
                StandardMaxOutputTokens = table.Column<int>(type: "int", nullable: false),
                StandardHourlyRequests = table.Column<int>(type: "int", nullable: false),
                StandardDailyTokens = table.Column<long>(type: "bigint", nullable: false),
                FeaturedMaxInputTokens = table.Column<int>(type: "int", nullable: false),
                FeaturedMaxOutputTokens = table.Column<int>(type: "int", nullable: false),
                FeaturedHourlyRequests = table.Column<int>(type: "int", nullable: false),
                FeaturedDailyTokens = table.Column<long>(type: "bigint", nullable: false),
                MaxCharacterPeople = table.Column<int>(type: "int", nullable: false, defaultValue: 100),
                MaxNotesPerPerson = table.Column<int>(type: "int", nullable: false, defaultValue: 4),
                MaxBytesPerNote = table.Column<int>(type: "int", nullable: false, defaultValue: 512),
                MaxGeneralNotes = table.Column<int>(type: "int", nullable: false, defaultValue: 32),
                MaxGeneralBytes = table.Column<int>(type: "int", nullable: false, defaultValue: 8192)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_NpcAgentWorldPolicies", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_NpcAgentDocumentGrants_ArtificialIntelligenceId",
            table: "NpcAgentDocumentGrants",
            column: "ArtificialIntelligenceId");

        migrationBuilder.CreateIndex(
            name: "IX_NpcAgentMemories_ArtificialIntelligenceId_NpcCharacterId_Sto~",
            table: "NpcAgentMemories",
            columns: new[] { "ArtificialIntelligenceId", "NpcCharacterId", "StoreKind", "SubjectType", "SubjectId" });

        migrationBuilder.CreateIndex(
            name: "IX_NpcAgentMemories_NpcCharacterId",
            table: "NpcAgentMemories",
            column: "NpcCharacterId");

        migrationBuilder.CreateIndex(
            name: "IX_NpcAgentRequestReservations_DayWindowUtc_IsSettled",
            table: "NpcAgentRequestReservations",
            columns: new[] { "DayWindowUtc", "IsSettled" });

        migrationBuilder.CreateIndex(
            name: "IX_NpcAgentRequestReservations_HourWindowUtc_ArtificialIntellig~",
            table: "NpcAgentRequestReservations",
            columns: new[] { "HourWindowUtc", "ArtificialIntelligenceId", "NpcCharacterId" });

        migrationBuilder.CreateIndex(
            name: "IX_NpcAgentRequestReservations_HourWindowUtc_WasSubmitted_IsAtt~",
            table: "NpcAgentRequestReservations",
            columns: new[] { "HourWindowUtc", "WasSubmitted", "IsAttentionRequest" });

        migrationBuilder.CreateIndex(
            name: "IX_NpcAgentRequestReservations_IsInFlight",
            table: "NpcAgentRequestReservations",
            column: "IsInFlight");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "NpcAgentActivations");

        migrationBuilder.DropTable(
            name: "NpcAgentDocumentGrants");

        migrationBuilder.DropTable(
            name: "NpcAgentMemories");

        migrationBuilder.DropTable(
            name: "NpcAgentRequestReservations");

        migrationBuilder.DropTable(
            name: "NpcAgentWorldPolicies");
    }
}
