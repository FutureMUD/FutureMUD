#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using DatabaseSeeder;
using DatabaseSeeder.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Database;
namespace MudSharp_Unit_Tests;
[TestClass]
public class OptionalSettingProductTests
{
	[TestMethod]
	public void BaseInstaller_DoesNotLoadOptionalSettingContentOrOfferItsSkillPreset()
	{

		using var db = new FuturemudDatabaseContext(new DbContextOptionsBuilder<FuturemudDatabaseContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
		var question = new SkillPackageSeeder().SeederQuestions.Single(x => x.Id == "skillpreset");
		var answer = question.Validator("Armageddon", db);
		Assert.IsFalse(answer.Success);
		var combat = new CombatSeeder().SeederQuestions.Single(x => x.Id == "skilloption").Validator("armageddon", db);
		Assert.IsFalse(combat.Success);
		Assert.IsFalse(db.ChangeTracker.HasChanges());
	}
}
