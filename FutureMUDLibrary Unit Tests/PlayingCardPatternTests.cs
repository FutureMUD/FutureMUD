#nullable enable

using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.GameItems.Prototypes;

namespace FutureMUDLibrary_Unit_Tests;

[TestClass]
public class PlayingCardPatternTests
{
	[TestMethod]
	public void Pattern_RoundTrip_PreservesOrderDuplicatesUnsuitedFacesAndWear()
	{
		var face = new PlayingCardFace("four", "flowers", "faded ink");
		var original = new PlayingCardPattern("blue waves", [face, new PlayingCardFace("fool"), face]);
		var printed = PlayingCardPattern.FromXml(XElement.Parse(original.ToXml().ToString()));
		Assert.IsTrue(printed.IsValid);
		Assert.AreEqual(original.Back, printed.Back);
		CollectionAssert.AreEqual(original.Faces.ToArray(), printed.Faces.ToArray());
		Assert.AreEqual("fool", printed.Faces[1].Name);
		Assert.AreEqual("four of flowers", printed.Faces[0].Name);
	}

	[TestMethod]
	[DataRow("")]
	[DataRow("{{1}}")]
	[DataRow("@")]
	[DataRow("back\n$1")]
	[DataRow("knave|knaves")]
	public void Pattern_InvalidOrEmoteLabels_DoNotReachOutput(string text)
	{
		Assert.IsFalse(new PlayingCardPattern("blue waves", [new PlayingCardFace(text)]).IsValid);
		Assert.IsFalse(new PlayingCardPattern(text, [new PlayingCardFace("knight")]).IsValid);
	}
}
