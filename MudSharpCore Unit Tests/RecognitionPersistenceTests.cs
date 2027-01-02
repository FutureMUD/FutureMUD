#nullable enable

using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Database;
using MudSharp.Form.Material;
using MudSharp.Framework;
using MudSharp.GameItems;
using MudSharp.RPG.Knowledge;
using MudSharp_Unit_Tests.Commands;

namespace MudSharp_Unit_Tests;

[TestClass]
[DoNotParallelize]
public class RecognitionPersistenceTests
{
	[TestMethod]
	public void SaveCloneAndReload_RecognitionRemainsOnDefinitionsAndItemRevisions()
	{
		using var database = new InMemoryDatabaseTestScope();
		using var scope = new FMDB();
		var world = new Mock<IFuturemud> { DefaultValue = DefaultValue.Mock };
		var builder = BuilderWorkflowRegressionTests.Actor(world.Object);
		var lore = Mock.Of<IKnowledge>(x => x.Id == 7 && x.Name == "Field Botany");
		var knowledges = new All<IKnowledge>();
		knowledges.Add(lore);
		world.SetupGet(x => x.Knowledges).Returns(knowledges);
		builder.SetupGet(x => x.Knowledges).Returns([lore]);
		var tags = new All<ITag>();
		tags.Add(Mock.Of<ITag>(x => x.Id == 1 && x.Name == "Silver Sprig" && x.FullName == "Silver Sprig"));
		tags.Add(Mock.Of<ITag>(x => x.Id == 2 && x.Name == "Dusk Sprig" && x.FullName == "Dusk Sprig"));
		world.SetupGet(x => x.Tags).Returns(tags);
		world.SetupGet(x => x.DefaultPlane).Returns(() => null!);
		var items = new RevisableAll<IGameItemProto>();
		world.SetupGet(x => x.ItemProtos).Returns(items);
		var solid = new Solid("dust", MaterialBehaviourType.Stone, world.Object);
		var liquid = new Liquid("fluid", world.Object);
		var gas = new Gas("vapour", world.Object);
		var item = new GameItemProto(world.Object, builder.Object.Account, "sprig", doNotAddHoldable: true);
		items.Add(item);
		foreach (var material in new Material[] { solid, liquid, gas })
		{
			Assert.IsNull(material.Recognition);
			Assert.IsTrue(material.BuildingCommand(builder.Object, new StringStack("recognition knowledge Field Botany")));
			Assert.IsTrue(material.BuildingCommand(builder.Object, new StringStack("recognition short test substance")));
			material.Save();
		}

		foreach (var option in new[] { "knowledge Field Botany", "short a dusk sprig", "add Dusk Sprig", "remove Silver Sprig" })
		{
			Assert.IsTrue(item.BuildingCommand(builder.Object, new StringStack($"recognition {option}")), option);
		}

		item.Save();
		database.Context.SaveChanges();
		var revision = (IGameItemProto)item.CreateNewRevision(builder.Object);
		var clone = item.Clone(builder.Object);
		var solidClone = solid.Clone("other dust", "other powder");
		var gasClone = gas.Clone("other vapour");
		var liquidClone = liquid.Clone("other fluid");
		database.Context.ChangeTracker.Clear();
		var loadedLiquid = new Liquid(database.Context.Liquids.Find(liquidClone.Id)!, world.Object);
		Assert.AreEqual("a clear liquid", loadedLiquid.Description);
		var loadedGas = new Gas(database.Context.Gases.Find(gasClone.Id)!, world.Object);
		Assert.AreEqual("vapour", loadedGas.MaterialDescription);
		foreach (var material in new IMaterial[]
		         {
			         new Solid(database.Context.Materials.Find(solid.Id)!, world.Object),
			         new Solid(database.Context.Materials.Find(solidClone.Id)!, world.Object),
			         new Liquid(database.Context.Liquids.Find(liquid.Id)!, world.Object), loadedLiquid,
			         new Gas(database.Context.Gases.Find(gas.Id)!, world.Object), loadedGas
		         })
		{
			Assert.AreEqual("test substance", material.VisibleDescription(builder.Object));
			Assert.AreEqual(material.MaterialDescription, material.VisibleName(null));
		}

		foreach (var proto in new IGameItemProto[] { item, revision, clone })
		{
			var row = database.Context.GameItemProtos.Find(proto.Id, proto.RevisionNumber)!;
			var rule = RecognitionRule.Load(world.Object, row.RecognitionData)!;
			Assert.IsTrue(rule.Recognises(builder.Object));
			Assert.AreEqual("a dusk sprig", rule.Short);
			Assert.AreEqual(1L, rule.RemovedTags.Single().Id);
			Assert.AreEqual(2L, rule.AddedTags.Single().Id);
			StringAssert.Contains(rule.Show(builder.Object), "Field Botany");
		}

		Assert.IsTrue(item.BuildingCommand(builder.Object, new StringStack("recognition remove clear")));
		Assert.IsEmpty(item.Recognition!.RemovedTags);
		Assert.AreEqual(2L, item.Recognition.AddedTags.Single().Id);
		Assert.IsTrue(item.BuildingCommand(builder.Object, new StringStack("recognition add clear")));
		Assert.IsEmpty(item.Recognition.AddedTags);
		Assert.AreEqual(1L, revision.Recognition!.RemovedTags.Single().Id);
	}
}
