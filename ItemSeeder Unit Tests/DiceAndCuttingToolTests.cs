#nullable enable

using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using DatabaseSeeder.Seeders;
using MudSharp.Framework;
using MudSharp.GameItems.Prototypes;
using MudSharp.Models;
using Tag = MudSharp.Models.Tag;

namespace MudSharp_Unit_Tests;

[TestClass]
public class DiceAndCuttingToolTests
{
	[TestMethod]
	public void StockPairs_UpgradeOneDieToAnIndependentPairWithoutReplacingSingleDice()
	{
		using var context = ItemSeederUnifiedCatalogueTests.Fixture();
		var single = new GameItemComponentProto
		{
			Id = 120, Type = "Dice", Name = "Dice_d6", Description = "A separate die.",
			Definition = "<Definition />", EditableItem = new EditableItem { RevisionStatus = 4, BuilderAccountId = 1 }
		};
		context.GameItemComponentProtos.Add(single);
		context.SaveChanges();
		var shared = Authored03Stock.PreindustrialLeisureBoneDicePair() with
		{
			Material = "oak", Tags = ["Market / Clothing"]
		};
		var legacy = new ItemSeeder().InstallCatalogueItemForTesting(context, shared with
		{
			Components = ["Holdable", "Destroyable_Misc", single.Name]
		});
		context.SaveChanges();
		var id = legacy.Id;
		context.ChangeTracker.Clear();
		var current = new ItemSeeder().InstallCatalogueItemForTesting(context, shared);
		context.SaveChanges();
		Assert.AreEqual(id, current.Id);
		var other = new ItemSeeder().InstallCatalogueItemForTesting(context,
			HistoricalSpecs01Stock.EarlymodernHouseholdDicePair() with
			{
				Material = "oak", Tags = ["Market / Clothing"]
			});
		context.SaveChanges();
		var pair = context.GameItemComponentProtos.Single(x => x.Type == "Dice" && x.Id != single.Id);
		foreach (var item in new[] { current, other })
		{
			var links = context.GameItemProtosGameItemComponentProtos.Where(x => x.GameItemProtoId == item.Id);
			Assert.AreEqual(1, links.Count(x => x.GameItemComponentProtoId == pair.Id));
			Assert.IsFalse(links.Any(x => x.GameItemComponentProtoId == single.Id));
		}

		var runtime = new MudSharp.GameItems.GameItemComponentManager().GetProto(pair, Mock.Of<IFuturemud>());
		Assert.IsInstanceOfType<DiceGameItemComponentProto>(runtime);
		var dice = (DiceGameItemComponentProto)runtime!;
		Assert.AreEqual(2, dice.DicePerItem);
		Assert.IsTrue(dice.IsFair);
		CollectionAssert.AreEqual(Enumerable.Range(1, 6).ToArray(), dice.Faces.Select(int.Parse).ToArray());
		Assert.AreEqual(single.Definition, context.GameItemComponentProtos.Single(x => x.Id == single.Id).Definition);
	}

	[TestMethod]
	public void StockFightingKnives_ResolveConfiguredCutPurseToolWithoutGrantingAllDaggers()
	{
		using var context = ItemSeederUnifiedCatalogueTests.Fixture();
		var tool = DefaultStaticSettings.DefaultStaticConfigurations["CutPurseToolTagName"];
		context.Tags.AddRange(new Tag { Id = 101, Name = "Separation", ParentId = 4 },
			new Tag { Id = 102, Name = "Cutting", ParentId = 101 },
			new Tag { Id = 103, Name = tool, ParentId = 102 });
		context.SaveChanges();
		foreach (var stock in new[]
		         {
			         Historical05Stock.MedievalMilitaryWornFightingKnife(),
			         Historical05Stock.MedievalMilitaryPlainFightingKnife(),
			         Historical05Stock.MedievalMilitaryWornIronDagger()
		         })
		{
			var definition = stock with
			{
				Material = "oak", Components = ["Holdable"],
				Tags = stock.Tags.Where(t => t.StartsWith("Functions / Separation /", StringComparison.Ordinal))
					.Append("Market / Clothing").ToArray()
			};
			var item = new ItemSeeder().InstallCatalogueItemForTesting(context, definition);
			context.SaveChanges();
			Assert.AreEqual(stock.Noun == "knife", item.GameItemProtosTags.Any(x => x.TagId == 103),
				stock.Metadata.StableKey);
		}
	}
}
