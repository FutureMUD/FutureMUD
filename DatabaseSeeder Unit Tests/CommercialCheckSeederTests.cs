#nullable enable

using System.Linq;
using DatabaseSeeder.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests;

[TestClass]
public class CommercialCheckSeederTests
{
	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void AccountingChecks_BothSkillPackages_EnableTrainingAndRespectCustomisation(bool package)
	{
		using var db = SkillCheckSeederFixture.CreateContext();
		SkillCheckSeederFixture.SeedChecks(db, package);
		var examination = db.Checks.Include(x => x.TraitExpression).Include(x => x.CheckTemplate)
			.Single(x => x.Type == (int)CheckType.CommercialExamination);
		var falsification = db.Checks.Include(x => x.TraitExpression).Include(x => x.CheckTemplate)
			.Single(x => x.Type == (int)CheckType.CommercialFalsification);
		Assert.IsTrue(examination.CheckTemplate.ImproveTraits);
		Assert.IsTrue(falsification.CheckTemplate.ImproveTraits);
		Assert.AreNotEqual(examination.TraitExpressionId, falsification.TraitExpressionId);
		examination.TraitExpression.Expression = "variable + 18";
		db.Checks.Remove(falsification);
		db.SaveChanges();
		db.ChangeTracker.Clear();
		EconomySeeder.EnsureCommercialChecks(db);
		EconomySeeder.EnsureCommercialChecks(db);
		db.SaveChanges();
		db.ChangeTracker.Clear();
		Assert.AreEqual("variable + 18", db.Checks.Include(x => x.TraitExpression)
			.Single(x => x.Type == (int)CheckType.CommercialExamination).TraitExpression.Expression);
		Assert.IsTrue(db.Checks.Include(x => x.CheckTemplate)
			.Single(x => x.Type == (int)CheckType.CommercialFalsification).CheckTemplate.ImproveTraits);
	}
}
