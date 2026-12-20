using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Database;
using MudSharp.Models;

#nullable enable

namespace MudSharp_Unit_Tests;

[TestClass]
public class EmploymentEquipmentModelTests
{
	[TestMethod]
	[TestCategory("Integration")]
	public void EquipmentModel_OneRegisterPerItem_DestructionRetainsEvidence()
	{
		using var db = new FuturemudDatabaseContext(new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseMySql("server=localhost;database=unused_model_only;uid=unused", ServerVersion.Parse("8.0.36-mysql")).Options);
		var entry = db.Model.FindEntityType(typeof(EmploymentEquipmentItem))!;
		Assert.AreEqual(nameof(EmploymentEquipmentItem.GameItemId), entry.FindPrimaryKey()!.Properties.Single().Name);
		Assert.AreEqual(Microsoft.EntityFrameworkCore.Metadata.ValueGenerated.Never,
			entry.FindPrimaryKey()!.Properties.Single().ValueGenerated);
		var rule = entry.GetForeignKeys().Single();
		Assert.AreEqual(typeof(EmploymentEquipmentRequirement), rule.PrincipalEntityType.ClrType);
		Assert.AreEqual(DeleteBehavior.Cascade, rule.DeleteBehavior);
		var key = new[] { nameof(EmploymentEquipmentItem.EmploymentHostStateId), nameof(EmploymentEquipmentItem.RuleKey) };
		CollectionAssert.AreEqual(key, rule.Properties.Select(x => x.Name).ToArray());
		CollectionAssert.AreEqual(key, rule.PrincipalKey.Properties.Select(x => x.Name).ToArray());
		CollectionAssert.AreEqual(key, entry.GetIndexes().Single().Properties.Select(x => x.Name).ToArray());
		Assert.IsFalse(entry.FindProperty(nameof(EmploymentEquipmentItem.InspectionJson))!.IsNullable);
		Assert.IsFalse(rule.PrincipalEntityType.FindProperty(nameof(EmploymentEquipmentRequirement.ConfigurationJson))!.IsNullable);
		Assert.AreEqual(typeof(EmploymentHostState),
			rule.PrincipalEntityType.GetForeignKeys().Single().PrincipalEntityType.ClrType);
	}
}
