#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Database;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.RPG.Checks;
using MudSharp.Work.Crafts;
using CraftRow = MudSharp.Models.Craft;

namespace MudSharp_Unit_Tests.Crafts;

[TestClass]
public class CraftQualityFormulaTests
{
	[TestMethod]
	[DataRow("ExpressionEngine.Expression", "5 + (outcome/3) + (variable/20)", ItemQuality.Excellent)]
	[DataRow("craftskill:42 / 10 + outcome / 3", "craftskill:42 / 10 + outcome / 3", ItemQuality.Good)]
	public void QualityFormula_PreservesReferenceQualityThroughCloneRevisionAndSave(
		string storedFormula, string effectiveFormula, ItemQuality expectedQuality)
	{
		var options = new DbContextOptionsBuilder<FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var craftList = new RevisableAll<ICraft>();
		world.SetupGet(x => x.Crafts).Returns(craftList);
		var trait = Mock.Of<ITraitDefinition>(x => x.Id == 42L);
		world.Setup(x => x.Traits.Get(42L)).Returns(trait);
		var account = Mock.Of<IAccount>(x => x.Id == 1L && x.Gameworld == world.Object);
		var crafter = new Mock<ICharacter>();
		crafter.SetupGet(x => x.Account).Returns(account);
		crafter.Setup(x => x.TraitValue(trait, TraitBonusContext.None)).Returns(40.0);
		var component = new Mock<IActiveCraftGameItemComponent>();
		component.SetupGet(x => x.QualityCheckOutcome).Returns(Outcome.Pass);
		component.SetupGet(x => x.UsedToolQualities).Returns(new Dictionary<ICraftTool, (ItemQuality, double)>());
		component.SetupGet(x => x.ConsumedInputs).Returns(new Dictionary<ICraftInput, (IPerceivable, ICraftInputData)>());
		var calculateQuality = typeof(Craft).GetMethod("GetReferenceQuality", BindingFlags.Instance | BindingFlags.NonPublic)!
			.CreateDelegate<Func<Craft, ICharacter, IActiveCraftGameItemComponent, ItemQuality>>();

		long cloneId;
		int newRevision;
		using (var scope = new InMemoryDatabaseTestScope(options))
		{
			var row = new CraftRow
			{
				Id = 1L,
				Name = "quality fixture",
				Blurb = "A recipe for testing quality.",
				Category = "crafting",
				ActionDescription = "making a product",
				ActiveCraftItemSdesc = "work in progress",
				CheckTraitId = trait.Id,
				CheckQualityWeighting = 1.0,
				QualityFormula = storedFormula,
				EditableItem = new MudSharp.Models.EditableItem { BuilderAccountId = account.Id }
			};
			scope.Context.Crafts.Add(row);
			scope.Context.SaveChanges();

			var loaded = new Craft(row, world.Object);
			craftList.Add(loaded);
			Assert.AreEqual(effectiveFormula, loaded.QualityFormula.OriginalFormulaText);
			Assert.AreEqual(expectedQuality, calculateQuality(loaded, crafter.Object, component.Object));

			var clone = (Craft)loaded.Clone(account, "copied quality fixture");
			var revision = (Craft)loaded.CreateNewRevision(crafter.Object);
			cloneId = clone.Id;
			newRevision = revision.RevisionNumber;
			Assert.AreNotEqual(loaded.Id, cloneId);
			Assert.IsTrue(newRevision > loaded.RevisionNumber);
			Assert.AreEqual(storedFormula, scope.Context.Crafts.AsNoTracking()
				.Single(x => x.Id == row.Id && x.RevisionNumber == row.RevisionNumber).QualityFormula);
			loaded.Save();
		}

		using var coldScope = new InMemoryDatabaseTestScope(options);
		foreach (var (id, revision) in new[] { (1L, 0), (cloneId, 0), (1L, newRevision) })
		{
			var stored = coldScope.Context.Crafts.AsNoTracking().Include(x => x.EditableItem)
				.Single(x => x.Id == id && x.RevisionNumber == revision);
			Assert.AreEqual(effectiveFormula, stored.QualityFormula, $"Craft #{id} revision {revision}");
			var reloaded = new Craft(stored, world.Object);
			Assert.AreEqual(expectedQuality, calculateQuality(reloaded, crafter.Object, component.Object),
				$"Craft #{id} revision {revision}");
		}
	}
}
