using System.Linq;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Migrations;
using MudSharp.Models;

#nullable enable

namespace MudSharp_Unit_Tests;

[TestClass]
public class ManagerGoalEvaluationInstantMigrationTests
{
	[TestMethod]
	public void ManagerGoalEvaluationInstant_LeavesLegacyTimesAndApprovalRecordsIntact()
	{
		var migration = new _20261214041649_ManagerGoalEvaluationInstant();
		var column = (AddColumnOperation)migration.UpOperations.Single();
		Assert.AreEqual("EmploymentManagerGoals", column.Table);
		Assert.AreEqual(nameof(EmploymentManagerGoalRecord.LastEvaluationMudInstant), column.Name);
		Assert.AreEqual("varchar(128)", column.ColumnType);
		Assert.IsTrue(column.IsNullable);
		Assert.IsNull(column.DefaultValue);
		Assert.IsNull(column.DefaultValueSql);

		var rollback = (DropColumnOperation)migration.DownOperations.Single();
		Assert.AreEqual(column.Table, rollback.Table);
		Assert.AreEqual(column.Name, rollback.Name);
	}
}
