using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261226023543_DiscordStoryDispatch : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "EventAlertsEnabled",
            table: "DiscordAccountLinks",
            type: "tinyint(1)",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "DiscordChannelId",
            table: "Boards",
            type: "varchar(20)",
            maxLength: 20,
            nullable: true,
            collation: "ascii_bin")
            .Annotation("MySql:CharSet", "ascii");

        migrationBuilder.CreateTable(
            name: "DiscordStoryDispatches",
            columns: table => new
            {
                Id = table.Column<string>(type: "varchar(36)", maxLength: 36, nullable: false, collation: "ascii_bin")
                    .Annotation("MySql:CharSet", "ascii"),
                ScriptedEventId = table.Column<long>(type: "bigint(20)", nullable: true),
                BoardPostId = table.Column<long>(type: "bigint(20)", nullable: true),
                Destination = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false, collation: "ascii_bin")
                    .Annotation("MySql:CharSet", "ascii"),
                Attempts = table.Column<int>(type: "int", nullable: false),
                NextAttemptUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                DeliveredUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DiscordStoryDispatches", x => x.Id);
                table.ForeignKey(
                    name: "FK_DiscordStoryDispatches_BoardPosts_BoardPostId",
                    column: x => x.BoardPostId,
                    principalTable: "BoardPosts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_DiscordStoryDispatches_ScriptedEvents_ScriptedEventId",
                    column: x => x.ScriptedEventId,
                    principalTable: "ScriptedEvents",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_DiscordStoryDispatches_BoardPostId",
            table: "DiscordStoryDispatches",
            column: "BoardPostId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_DiscordStoryDispatches_NextAttemptUtc",
            table: "DiscordStoryDispatches",
            column: "NextAttemptUtc");

        migrationBuilder.CreateIndex(
            name: "IX_DiscordStoryDispatches_ScriptedEventId",
            table: "DiscordStoryDispatches",
            column: "ScriptedEventId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "DiscordStoryDispatches");

        migrationBuilder.DropColumn(
            name: "EventAlertsEnabled",
            table: "DiscordAccountLinks");

        migrationBuilder.DropColumn(
            name: "DiscordChannelId",
            table: "Boards");
    }
}
