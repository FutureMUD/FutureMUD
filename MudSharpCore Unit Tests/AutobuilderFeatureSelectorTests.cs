#nullable enable

using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Framework;
using MudSharp.Construction.Autobuilder.Areas.Features;
using MudSharp.Construction.Autobuilder.Rooms;

namespace MudSharp_Unit_Tests;

[TestClass]
public class AutobuilderFeatureSelectorTests
{
	[TestMethod]
	public void SimpleDescriptionSelector_MatchesGeneratedNamesIgnoringCaseAndPreservesAuthoredText()
	{
		var actor = new Mock<ICharacter> { DefaultValue = DefaultValue.Mock };
		var element = new AutobuilderRandomDescriptionElement(null!);
		element.BuildingCommand(actor.Object, new StringStack("tag WOODLAND Required"));

		Assert.IsTrue(element.Applies(null!, new[] { "Woodland", "REQUIRED" }));
		Assert.IsFalse(element.Applies(null!, new[] { "Woodland" }));
		CollectionAssert.AreEqual(new[] { "WOODLAND", "Required" }, element.Tags.ToArray());
		element.BuildingCommand(actor.Object, new StringStack("tag required"));
		var reloaded = new AutobuilderRandomDescriptionElement(element.SaveToXml(), null!);
		CollectionAssert.AreEqual(new[] { "WOODLAND" }, reloaded.Tags.ToArray());
		Assert.IsTrue(reloaded.Applies(null!, new[] { "Woodland" }));
	}

	[TestMethod]
	public void RoadDescriptionSelector_MatchesGeneratedTagAndExtraRequirementsIgnoringCase_AndKeepsDirections()
	{
		var element = new AutobuilderRoadRandomDescriptionElement(Xml("Main Road,Required", "$directions lead onward."), null!);
		var tags = new[] { "main road=n,sw", "REQUIRED" };

		Assert.IsTrue(element.Applies(null!, tags));
		Assert.IsFalse(element.Applies(null!, new[] { "main road=n,sw" }));
		Assert.IsFalse(element.Applies(null!, new[] { "Old Main Road=n,sw", "REQUIRED" }));
		var result = element.TextForTags(null!, tags);
		Assert.AreEqual("North and South-West lead onward.", result.DescriptionText);
		Assert.AreEqual("Main Road", element.Tags.First());
	}

	[TestMethod]
	public void AdjacentFeature_SaveReload_RetainsTypeAndDirectionalTags()
	{
		var feature = new AdjacentFeature(null!, "Statue");
		feature.DirectionAdjacencyTags[CardinalDirection.North] = "Statue north";
		var saved = feature.SaveToXml();
		Assert.AreEqual("adjacent", (string?)saved.Attribute("type"));
		var reloaded = new AdjacentFeature(saved, null!);
		Assert.AreEqual("Statue adjacent", reloaded.AdjacentFeatureTag);
		Assert.AreEqual("Statue north", reloaded.DirectionAdjacencyTags[CardinalDirection.North]);

		var group = new SimpleFeatureGroup { Name = "Monument" };
		group.Features.Add(feature);
		var savedGroup = group.SaveToXml();
		var reloadedGroup = new SimpleFeatureGroup(savedGroup, null!);
		Assert.AreEqual("Monument", reloadedGroup.Name);
		Assert.IsInstanceOfType<AdjacentFeature>(reloadedGroup.Features.Single());
		var loadedAdjacentFeature = (AdjacentFeature)reloadedGroup.Features.Single();
		Assert.AreEqual("Statue north", loadedAdjacentFeature.DirectionAdjacencyTags[CardinalDirection.North]);
		var origin = new Mock<IRoom>();
		var north = Mock.Of<IRoom>();
		var east = Mock.Of<IRoom>();
		origin.Setup(x => x.ExitsFor(null!, false)).Returns(new[] { Mock.Of<IRoomExit>(x => x.Destination == north) });
		var roomMap = new[,] { { origin.Object, north }, { east, Mock.Of<IRoom>() } };
		var featureMap = new[,] { { new List<string>(), new List<string>() }, { new List<string>(), new List<string>() } };
		loadedAdjacentFeature.ApplyFeature(roomMap, featureMap, 0, 0);
		CollectionAssert.AreEqual(new[] { "Statue" }, featureMap[0, 0]);
		CollectionAssert.AreEqual(new[] { "Statue adjacent", "Statue north" }, featureMap[0, 1]);
		Assert.IsEmpty(featureMap[1, 0]);

		// Legacy groups without a persisted name remain loadable and unnamed.
		savedGroup.Element("Name")!.Remove();
		Assert.AreEqual(string.Empty, new SimpleFeatureGroup(savedGroup, null!).Name);

		var legacyGroup = new XElement(savedGroup);
		var legacyFeature = legacyGroup.Element("Features")!.Elements().Single();
		legacyFeature.SetAttributeValue("type", "none");
		Assert.IsInstanceOfType<AdjacentFeature>(new SimpleFeatureGroup(legacyGroup, null!).Features.Single());
		Assert.IsInstanceOfType<AdjacentFeature>(new UniformFeatureGroup(legacyGroup, null!).Features.Single());
	}

	private static XElement Xml(string tags, string text = "text") => new("Description",
		new XAttribute("type", "road"),
		new XElement("Text", text),
		new XElement("RoomNameText", "{0}"),
		new XElement("Weight", 1),
		new XElement("Tags", tags),
		new XElement("Terrains"));
}
