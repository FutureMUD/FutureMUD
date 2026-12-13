#nullable enable

using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Commands.Helpers;
using MudSharp.Commands.Modules;
using MudSharp.Construction;
using MudSharp.Construction.Autobuilder;
using MudSharp.Construction.Autobuilder.Areas;
using MudSharp.Construction.Autobuilder.Areas.Features;
using MudSharp.Database;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.Models;
using MudSharp.PerceptionEngine;

namespace MudSharp_Unit_Tests;

[TestClass]
[DoNotParallelize]
public class AutobuilderLegacyTemplateTests
{
	[TestMethod]
	[DataRow(0)]
	[DataRow(5)]
	public void LoadAutobuilderTemplates_UnsupportedRiver_KeepsTheSavedRowAndLoadsHealthyTemplates(int healthyCount)
	{
		const string legacyXml = """<Template><Groups><Group type="river"><OldData /></Group></Groups></Template>""";
		using var database = new InMemoryDatabaseTestScope();
		using var session = new FMDB();
		var db = database.Context;
		var legacy = new AutobuilderAreaTemplate
		{
			Id = 1,
			Name = "Feature Rectangle",
			TemplateType = "room by terrain random features",
			Definition = legacyXml
		};
		db.AutobuilderAreaTemplates.Add(legacy);
		db.AutobuilderAreaTemplates.AddRange(Enumerable.Range(2, healthyCount).Select(id => new AutobuilderAreaTemplate
		{
			Id = id,
			Name = $"Healthy template {id}",
			TemplateType = "rectangle",
			Definition = "<Template />"
		}));
		db.SaveChanges();

		using (var world = new Futuremud(null))
		using (var output = new StringWriter())
		{
			var originalConsole = Console.Out;
			try
			{
				Console.SetOut(output);
				((IFuturemudLoader)world).LoadAutobuilderTemplates();
			}
			finally
			{
				Console.SetOut(originalConsole);
			}

			var warning = output.ToString();
			StringAssert.Contains(warning, "'Feature Rectangle' (ID 1)");
			StringAssert.Contains(warning, "unsupported river feature group");
			StringAssert.Contains(warning, "then restart");
			Assert.AreEqual(5, world.AutobuilderAreas.Count);
			Assert.IsFalse(world.AutobuilderAreas.Has(1));
			foreach (var id in Enumerable.Range(2, healthyCount))
			{
				Assert.IsTrue(world.AutobuilderAreas.Has(id));
			}

			var builder = new Mock<ICharacter>();
			var handler = new Mock<IOutputHandler>();
			builder.SetupGet(x => x.Gameworld).Returns(world);
			builder.SetupGet(x => x.OutputHandler).Returns(handler.Object);
			var healthy = world.AutobuilderAreas.First();
			var healthyName = healthy.Name;
			EditableItemHelper.AreaBuilder.EditableNewAction(builder.Object,
				new StringStack("\"Feature Rectangle\" rectangle"));
			EditableItemHelper.AreaBuilder.EditableCloneAction(builder.Object,
				new StringStack($"{healthy.Id} feature rectangle"));
			Assert.IsFalse(healthy.BuildingCommand(builder.Object, new StringStack("name Feature Rectangle")));
			Assert.AreEqual(healthyName, healthy.Name);
			handler.Verify(x => x.Send(
				"There is already an autobuilder area template with that name. Names must be unique.", true, false),
				Times.Exactly(3));

			builder.Setup(x => x.CombinedEffectsOfType<BuilderEditingEffect<IAutobuilderArea>>())
				.Returns([new BuilderEditingEffect<IAutobuilderArea>(builder.Object) { EditingItem = healthy }]);
			typeof(RoomBuilderModule).GetMethod("AutoArea", BindingFlags.NonPublic | BindingFlags.Static)!
				.Invoke(null, [builder.Object, "autoarea set name Feature Rectangle"]);
			Assert.AreEqual(healthyName, healthy.Name);
			handler.Verify(x => x.Send(It.Is<string>(message => message.Contains("reserved by an unavailable saved area")),
				true, false), Times.Once);
		}

		db.ChangeTracker.Clear();
		Assert.AreEqual(6, db.AutobuilderAreaTemplates.Count());
		var savedLegacy = db.AutobuilderAreaTemplates.Single(x => x.Name == legacy.Name);
		Assert.AreEqual(1L, savedLegacy.Id);
		Assert.AreEqual(legacyXml, savedLegacy.Definition);

		savedLegacy.Definition = "<Template><Groups /></Template>";
		db.SaveChanges();
		using var restarted = new Futuremud(null);
		((IFuturemudLoader)restarted).LoadAutobuilderTemplates();
		Assert.AreEqual(6, restarted.AutobuilderAreas.Count);
		Assert.AreEqual("Feature Rectangle", restarted.AutobuilderAreas.Get(1)?.Name);
	}

	[TestMethod]
	public void LoadAndCloneRandomFeatures_KeepNamedGroupsAndGiveUnnamedLegacyGroupsAnEditableName()
	{
		using var database = new InMemoryDatabaseTestScope();
		using var session = new FMDB();
		AutobuilderAreaTerrainRectangleRandomFeatures.RegisterAutobuilderLoader();
		var world = Mock.Of<IFuturemud>();
		var simple = new SimpleFeatureGroup().SaveToXml();
		var uniform = new UniformFeatureGroup().SaveToXml();
		var road = new RoadFeatureGroup().SaveToXml();
		uniform.SetAttributeValue("name", "Group 1");
		road.SetAttributeValue("name", "Paths");
		var definition = new XElement("Template", new XElement("Groups", simple, uniform, road));
		var original = (AutobuilderAreaTerrainRectangleRandomFeatures)AutobuilderFactory.LoadArea(new AutobuilderAreaTemplate
		{
			Id = 21,
			Name = "Wilderness",
			TemplateType = "room by terrain random features",
			Definition = definition.ToString()
		}, world);

		var clone = (AutobuilderAreaTerrainRectangleRandomFeatures)original.Clone("Wilderness Copy");
		var expectedNames = new[] { "Group 2", "Group 1", "Paths" };
		CollectionAssert.AreEqual(expectedNames, original.TerrainFeatureGroups.Select(x => x.Name).ToArray());
		CollectionAssert.AreEqual(expectedNames, clone.TerrainFeatureGroups.Select(x => x.Name).ToArray());
		CollectionAssert.AreEqual(new[] { typeof(SimpleFeatureGroup), typeof(UniformFeatureGroup), typeof(RoadFeatureGroup) },
			clone.TerrainFeatureGroups.Select(x => x.GetType()).ToArray());
		var savedClone = database.Context.AutobuilderAreaTemplates.Single(x => x.Id == clone.Id);
		var savedGroups = XElement.Parse(savedClone.Definition).Element("Groups")!;
		CollectionAssert.AreEqual(expectedNames, savedGroups.Elements().Select(x => (string?)x.Attribute("name")).ToArray());
		var savedRoad = savedGroups.Elements().Last();
		Assert.AreEqual("road", savedRoad.Element("BaseFeature")?.Value);
		Assert.AreEqual("straight road", savedRoad.Element("StraightRoadFeature")?.Value);
	}
}
