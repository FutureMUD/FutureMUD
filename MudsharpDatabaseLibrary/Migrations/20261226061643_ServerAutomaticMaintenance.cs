using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261226061643_ServerAutomaticMaintenance : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "DetailsExpired",
            table: "DiscordRemoteInvocations",
            type: "tinyint(1)",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AlterColumn<Guid>(
            name: "LifecycleId",
            table: "CharacterArchives",
            type: "char(36)",
            nullable: true,
            collation: "ascii_general_ci",
            oldClrType: typeof(Guid),
            oldType: "char(36)")
            .OldAnnotation("Relational:Collation", "ascii_general_ci");

        migrationBuilder.CreateTable(
            name: "ServerMaintenanceTasks",
            columns: table => new
            {
                TaskKey = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Revision = table.Column<long>(type: "bigint", nullable: false),
                IntervalMinutes = table.Column<int>(type: "int", nullable: true),
                NextRunUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                ConfiguredByAccountId = table.Column<long>(type: "bigint", nullable: true),
                Cursor = table.Column<long>(type: "bigint", nullable: false),
                LastStartedUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                LastFinishedUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                LastRunByAccountId = table.Column<long>(type: "bigint", nullable: true),
                LastOutcome = table.Column<string>(type: "varchar(24)", maxLength: 24, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                LastResult = table.Column<string>(type: "text", nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                RecentRuns = table.Column<string>(type: "mediumtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ServerMaintenanceTasks", x => x.TaskKey);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_MagicSpellLifecycles_RemainsItemId",
            table: "MagicSpellLifecycles",
            column: "RemainsItemId");

        migrationBuilder.CreateIndex(
            name: "IX_GameItems_OwnerId",
            table: "GameItems",
            column: "OwnerId");

        migrationBuilder.CreateIndex(
            name: "IX_GameItems_PositionTargetId",
            table: "GameItems",
            column: "PositionTargetId");

        migrationBuilder.CreateIndex(
            name: "IX_GameItemComponents_Prototype_Item",
            table: "GameItemComponents",
            columns: new[] { "GameItemComponentProtoId", "GameItemComponentProtoRevision", "GameItemId" });

        migrationBuilder.CreateIndex(
            name: "IX_DiscordRemoteInvocations_DetailsExpired_CreatedUtc",
            table: "DiscordRemoteInvocations",
            columns: new[] { "DetailsExpired", "CreatedUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_Crimes_ThirdPartyId",
            table: "Crimes",
            column: "ThirdPartyId");

        migrationBuilder.CreateIndex(
            name: "IX_Characters_PositionTargetId",
            table: "Characters",
            column: "PositionTargetId");

        migrationBuilder.CreateIndex(
            name: "IX_CharacterInstances_PositionTargetId",
            table: "CharacterInstances",
            column: "PositionTargetId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Check the existing rows before removing any tables or indexes. The prior
        // schema cannot represent an ordinary archive without inventing a spell ID.
        migrationBuilder.Sql("ALTER TABLE `CharacterArchives` ADD CONSTRAINT `CK_ArchiveDowngrade` CHECK (`LifecycleId` IS NOT NULL)");

        migrationBuilder.AlterColumn<Guid>(
            name: "LifecycleId",
            table: "CharacterArchives",
            type: "char(36)",
            nullable: false,
            collation: "ascii_general_ci",
            oldClrType: typeof(Guid),
            oldType: "char(36)",
            oldNullable: true)
            .OldAnnotation("Relational:Collation", "ascii_general_ci");

        migrationBuilder.Sql("ALTER TABLE `CharacterArchives` DROP CHECK `CK_ArchiveDowngrade`");
        migrationBuilder.DropTable(
            name: "ServerMaintenanceTasks");

        migrationBuilder.DropIndex(
            name: "IX_MagicSpellLifecycles_RemainsItemId",
            table: "MagicSpellLifecycles");

        migrationBuilder.DropIndex(
            name: "IX_GameItems_OwnerId",
            table: "GameItems");

        migrationBuilder.DropIndex(
            name: "IX_GameItems_PositionTargetId",
            table: "GameItems");

        migrationBuilder.DropIndex(
            name: "IX_GameItemComponents_Prototype_Item",
            table: "GameItemComponents");

        migrationBuilder.DropIndex(
            name: "IX_DiscordRemoteInvocations_DetailsExpired_CreatedUtc",
            table: "DiscordRemoteInvocations");

        migrationBuilder.DropIndex(
            name: "IX_Crimes_ThirdPartyId",
            table: "Crimes");

        migrationBuilder.DropIndex(
            name: "IX_Characters_PositionTargetId",
            table: "Characters");

        migrationBuilder.DropIndex(
            name: "IX_CharacterInstances_PositionTargetId",
            table: "CharacterInstances");

        migrationBuilder.DropColumn(
            name: "DetailsExpired",
            table: "DiscordRemoteInvocations");
    }
}
