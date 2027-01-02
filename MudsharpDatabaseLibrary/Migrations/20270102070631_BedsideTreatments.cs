using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20270102070631_BedsideTreatments : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "BedsideTreatments",
            columns: table => new
            {
                ActionId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                Step = table.Column<int>(type: "int", nullable: false),
                StartedUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                OperatorId = table.Column<long>(type: "bigint", nullable: false),
                PatientId = table.Column<long>(type: "bigint", nullable: false),
                BodyId = table.Column<long>(type: "bigint", nullable: false),
                WoundId = table.Column<long>(type: "bigint", nullable: false),
                BodypartId = table.Column<long>(type: "bigint", nullable: true),
                HospitalRequestId = table.Column<long>(type: "bigint", nullable: true),
                TreatmentType = table.Column<int>(type: "int", nullable: false),
                RawDifficulty = table.Column<int>(type: "int", nullable: false),
                Difficulty = table.Column<int>(type: "int", nullable: false),
                Outcome = table.Column<int>(type: "int", nullable: true),
                Disposition = table.Column<int>(type: "int", nullable: false),
                ItemId = table.Column<long>(type: "bigint", nullable: true),
                ComponentId = table.Column<long>(type: "bigint", nullable: true),
                UsesBefore = table.Column<int>(type: "int", nullable: true),
                UsesAfter = table.Column<int>(type: "int", nullable: true),
                DrugId = table.Column<long>(type: "bigint", nullable: true),
                ContactGrams = table.Column<double>(type: "double", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BedsideTreatments", x => new { x.ActionId, x.Step });
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_BedsideTreatments_ComponentId_Disposition",
            table: "BedsideTreatments",
            columns: new[] { "ComponentId", "Disposition" });

        migrationBuilder.CreateIndex(
            name: "IX_BedsideTreatments_HospitalRequestId_TreatmentType",
            table: "BedsideTreatments",
            columns: new[] { "HospitalRequestId", "TreatmentType" });

        migrationBuilder.CreateIndex(
            name: "IX_BedsideTreatments_WoundId_Disposition",
            table: "BedsideTreatments",
            columns: new[] { "WoundId", "Disposition" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "BedsideTreatments");
    }
}
