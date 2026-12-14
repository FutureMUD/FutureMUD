using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MudSharp.Migrations;

/// <inheritdoc />
public partial class _20261214041649_ManagerGoalEvaluationInstant : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "LastEvaluationMudInstant",
            table: "EmploymentManagerGoals",
            type: "varchar(128)",
            nullable: true,
            collation: "utf8_general_ci")
            .Annotation("MySql:CharSet", "utf8");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "LastEvaluationMudInstant",
            table: "EmploymentManagerGoals");
    }
}
